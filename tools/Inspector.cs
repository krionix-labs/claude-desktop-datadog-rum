using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.Web.Script.Serialization;
using Microsoft.Win32;

namespace Krionix
{
    // Only read packed JavaScript. No extraction to disk and no execution of client code.
    class Archive
    {
        public class Entry
        {
            public Dictionary<string, Entry> files { get; set; }
            public string offset { get; set; }
            public long size { get; set; }
            public bool unpacked { get; set; }
        }

        public string Name, Hash;
        public int Modules, Skipped;
        const int MaxModule = 64000000;
        long remaining = 800000000;
        long start;
        BinaryReader reader;
        Action<string, string> visit;

        public void Read(string path, Action<string, string> visitor)
        {
            Name = Path.GetFileName(path);
            visit = visitor;
            using (reader = new BinaryReader(File.OpenRead(path)))
            using (var sha = SHA256.Create())
            {
                if (reader.BaseStream.Length > 2000000000) throw new InvalidDataException();
                Hash = BitConverter.ToString(sha.ComputeHash(reader.BaseStream)).Replace("-", "").ToLowerInvariant();
                reader.BaseStream.Position = 0;
                if (reader.ReadInt32() != 4) throw new InvalidDataException();
                int header = reader.ReadInt32();
                int payload = reader.ReadInt32();
                int length = reader.ReadInt32();
                start = 8L + header;
                if (header < 10 || header > 32000000 || payload != header-4 ||
                    length < 2 || length > header-8 || start > reader.BaseStream.Length)
                    throw new InvalidDataException();
                string json = Encoding.UTF8.GetString(reader.ReadBytes(length));
                var parser = new JavaScriptSerializer { MaxJsonLength = 32000000, RecursionLimit = 64 };
                Entry root = parser.Deserialize<Entry>(json);
                if (root == null || root.files == null) throw new InvalidDataException();
                Walk(root, "");
            }
        }

        void Walk(Entry parent, string prefix)
        {
            foreach (var item in parent.files)
            {
                Entry entry = item.Value;
                if (entry == null) throw new InvalidDataException();
                string name = prefix + item.Key;
                if (entry.files != null)
                {
                    Walk(entry, name + "/");
                    continue;
                }
                if (!Regex.IsMatch(name, @"\.(?:mjs|cjs|js)$", RegexOptions.IgnoreCase)) continue;
                long offset;
                if (entry.unpacked || entry.size > MaxModule || entry.offset == null)
                {
                    Skipped++;
                    continue;
                }
                if (entry.size < 0 || !long.TryParse(entry.offset, out offset) || offset < 0 ||
                    offset > reader.BaseStream.Length - start - entry.size || (remaining -= entry.size) < 0)
                    throw new InvalidDataException();
                reader.BaseStream.Position = start + offset;
                byte[] data = reader.ReadBytes((int)entry.size);
                if (data.Length != entry.size) throw new EndOfStreamException();
                visit(name, Encoding.UTF8.GetString(data));
                Modules++;
            }
        }
    }

    static class Language
    {
        public static bool Russian = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ru";
        public static string Pick(string en, string ru) { return Russian ? ru : en; }
    }

    class Inspector
    {
        // Initialize translated rules after the command-line language override.
        static Inspector() {}
        public const string Reference = "1677f0f5732ab8b874d5631f8e207e721f4c9b6ccc7e194fa963851dc42fb86a";
        public const string Title = "Claude Telemetry Inspector";
        public string Version = Language.Pick("unknown", "не определена");
        public List<Archive> Archives = new List<Archive>();
        public List<string> Notes = new List<string>();
        public SortedDictionary<string, int> Literal = new SortedDictionary<string, int>(StringComparer.Ordinal);
        public SortedDictionary<string, int> Linked = new SortedDictionary<string, int>(StringComparer.Ordinal);
        public SortedSet<string> Fields = new SortedSet<string>();
        public SortedSet<string> Logs = new SortedSet<string>();
        public Dictionary<string, SortedSet<string>> Hits = new Dictionary<string, SortedSet<string>>();
        public bool BindingFound;
        public bool Exact { get { return Archives.Any(a=>a.Hash==Reference); } }

        // Match concrete SDK, configuration and endpoint markers, never a brand name alone.
        static readonly Dictionary<string,string[]> Rules = new Dictionary<string,string[]> {
            {Language.Pick("Datadog · user monitoring", "Datadog · мониторинг интерфейса"), new[]{"@datadog/browser-rum", "browser-intake-us5-datadoghq.com", "datadogRum", "datadog-rum"}},
            {Language.Pick("Anthropic · event intake paths", "Anthropic · пути приёма событий"), new[]{"/api/v2/rum","/api/event_logging/","/api/frame/telemetry","/_s/telemetry"}},
            {Language.Pick("Errors · Sentry", "Ошибки · Sentry"),new[]{"@sentry/","sentry.javascript.electron",".ingest.sentry.io","sentry_key="}},
            {Language.Pick("Crash reports · Electron", "Отчёты о сбоях · Electron"),new[]{"crashReporter.start(","crash-reports","submitURL:"}},
            {Language.Pick("OpenTelemetry · diagnostics", "OpenTelemetry · инструменты диагностики"),new[]{"@opentelemetry/","OTEL_EXPORTER_OTLP","/v1/traces","/v1/logs","/v1/metrics"}},
            {Language.Pick("Experiments · GrowthBook", "Эксперименты · GrowthBook"),new[]{"cdn.growthbook.io","@growthbook/","GrowthBook("}},
            {Language.Pick("Experiments · Statsig", "Эксперименты · Statsig"),new[]{"statsigapi.net","@statsig/","statsig_hashing_algorithm"}},
            {Language.Pick("Support · Intercom", "Поддержка · Intercom"),new[]{"api-iam.intercom.io","intercomSettings","intercom-reporting.com","widget.intercom.io"}},
            {Language.Pick("Analytics · Segment", "Аналитика · Segment"),new[]{"api.segment.io","cdn.segment.com","@segment/analytics"}},
            {Language.Pick("Analytics · Amplitude", "Аналитика · Amplitude"),new[]{"api2.amplitude.com","@amplitude/analytics"}},
            {Language.Pick("Analytics · PostHog", "Аналитика · PostHog"),new[]{"posthog.init(","app.posthog.com","us.i.posthog.com"}},
            {Language.Pick("Analytics · Mixpanel", "Аналитика · Mixpanel"),new[]{"api.mixpanel.com","mixpanel.init("}},
            {Language.Pick("Web analytics · Google", "Веб-аналитика · Google"),new[]{"google-analytics.com/g/collect","googletagmanager.com/gtag"}},
            {Language.Pick("FullStory · session replay", "FullStory · воспроизведение сессий"),new[]{"fullstory.com/s/fs.js","@fullstory/browser"}},
            {Language.Pick("LogRocket · session replay", "LogRocket · воспроизведение сессий"),new[]{"LogRocket.init("}},
            {Language.Pick("Clarity · session replay", "Clarity · воспроизведение сессий"),new[]{"clarity.ms/tag/"}},
            {Language.Pick("Hotjar · session replay", "Hotjar · воспроизведение сессий"),new[]{"static.hotjar.com"}},
            {Language.Pick("General APIs · purpose unknown", "Общие механизмы · назначение требует проверки"),new[]{".sendBeacon(",".analytics.track(",".reportSpan(","ReportingObserver("}}
        };

        public class Check
        {
            public string Name, Status, Comment;
            public string[] Found, Missing, Markers;
        }

        public static readonly string Found = Language.Pick("Detected", "Обнаружено");
        public static readonly string Absent = Language.Pick("Not detected", "Не обнаружено");
        public static readonly string Partial = Language.Pick("Partial", "Частично");
        public static readonly string Unchecked = Language.Pick("Not checked", "Не проверено");
        public List<Check> Checks = new List<Check>();
        readonly HashSet<string> readLogs = new HashSet<string>();
        static readonly string[] logNames = {"main.log", "claude.ai-web.log"};

        void AddCheck(string name, string[] markers, Func<string,bool> matched, string reason, string gap)
        {
            var found = markers.Where(matched).ToArray();
            string status = reason != null ? Unchecked : found.Length > 0 ? Found : gap != null ? Partial : Absent;
            string comment = reason;
            if (reason == null)
            {
                comment = found.Length > 0
                    ? Language.Pick("Matched ", "Совпало ") + found.Length + Language.Pick(" of ", " из ") + markers.Length + ". " + found[0]
                    : Language.Pick("Markers checked: ", "Проверено меток: ") + markers.Length + Language.Pick(". No matches.", ". Совпадений нет.");
                if (gap != null) comment += " " + gap;
            }
            Checks.Add(new Check {
                Markers = markers, Name = name, Status = status, Comment = comment, Found = found,
                Missing = reason == null ? markers.Except(found).ToArray() : new string[0]
            });
        }

        public void Checklist(bool completed, bool logs)
        {
            Checks.Clear();
            string pending = completed ? null : Language.Pick("Scan pending.", "Проверка ещё не выполнена.");
            var gaps = new List<string>();
            foreach (string file in new[]{"ion-dist.asar","app.asar"})
            {
                var archive = Archives.FirstOrDefault(a=>a.Name==file);
                if (archive==null || archive.Modules==0) gaps.Add(file+Language.Pick(" unavailable or empty.", " без данных."));
                else if (archive.Skipped>0) gaps.Add(file+Language.Pick(" partially scanned.", " проверен частично."));
            }
            string gap = gaps.Count==0 ? null : String.Join(" ",gaps);
            foreach (var rule in Rules)
            {
                SortedSet<string> hits;
                Hits.TryGetValue(rule.Key,out hits);
                AddCheck(rule.Key,rule.Value,
                    marker=>hits!=null && hits.Any(x=>x.StartsWith(marker+"  ·  ",StringComparison.Ordinal)),pending,gap);
            }
            var web = Archives.FirstOrDefault(a=>a.Name=="ion-dist.asar");
            string unavailable = pending ?? (web==null || web.Modules==0 ? Language.Pick("No modules from ion-dist.asar.", "Нет модулей ion-dist.asar.") : null);
            string webGap = web!=null && web.Skipped>0 ? Language.Pick("Some modules were skipped.", "Часть модулей пропущена.") : null;
            var settings = new Dictionary<string,string> {
                {"sessionSampleRate",Language.Pick("RUM session sampling", "Доля сессий RUM")},
                {"sessionReplaySampleRate",Language.Pick("Replay sampling", "Доля сессий с воспроизведением")},
                {"trackUserInteractions",Language.Pick("Automatic interaction tracking", "Автоматический учёт действий")},
                {"trackLongTasks",Language.Pick("Long tasks", "Длительные операции")},
                {"trackResources",Language.Pick("Network resources", "Сетевые ресурсы")},
                {"trackViewsManually",Language.Pick("Manual view tracking", "Ручной учёт просмотров")},
                {"trackingConsent",Language.Pick("Tracking consent", "Разрешение на сбор")},
                {"defaultPrivacyLevel",Language.Pick("Data masking", "Маскирование данных")}
            };
            foreach (var setting in settings)
            {
                string key=setting.Key;
                string prefix=key+" = ";
                AddCheck("RUM · "+setting.Value, new[]{key}, k=>Fields.Any(f=>f.StartsWith(prefix)), unavailable,webGap);
                Check row = Checks.Last();
                if (row.Found.Length>0)
                {
                    var values=Fields.Where(f=>f.StartsWith(prefix)).Select(f=>f.Substring(prefix.Length));
                    string value=String.Join(", ",values);
                    if (value=="false") value=Language.Pick("Disabled in configuration", "Выключено в конфигурации");
                    if (value=="true") value=Language.Pick("Enabled in configuration", "Включено в конфигурации");
                    if (key.EndsWith("SampleRate") && Regex.IsMatch(value,@"^\d+$")) value+=" %";
                    row.Comment=value+(webGap==null ? "" : ". "+webGap);
                }
                else if (unavailable==null) row.Comment=Language.Pick("Setting not found in the expected format. ", "Параметр не найден в знакомом формате. ")+webGap;
            }
            AddCheck(Language.Pick("RUM · user fields", "RUM · поля пользователя"),new[]{"account.uuid","install_id","organization_id","plan","org_type"},
                k=>Fields.Contains("setUser · "+k),unavailable,webGap);
            AddCheck(Language.Pick("RUM · consent controls", "RUM · управление согласием"),new[]{"anthropic-consent-preferences","setTrackingConsent"},
                k=>Fields.Any(f=>f.EndsWith(" · "+k)),unavailable,webGap);
            foreach (string file in logNames)
            {
                string reason = pending ?? (!logs ? Language.Pick("Log search is off.", "Поиск в журналах отключён.") :
                    !readLogs.Contains(file) ? Language.Pick("File missing or inaccessible.", "Файл отсутствует или недоступен.") : null);
                AddCheck(Language.Pick("Log · ", "Журнал · ")+file,LogMarkers,k=>Logs.Contains(file+" · "+k),reason,null);
            }
            foreach(string name in new[]{Language.Pick("Network transmission", "Сетевая отправка"),Language.Pick("Transmitted content", "Содержимое передачи"),Language.Pick("Current consent", "Текущее согласие")})
                AddCheck(name,new string[0], k=>false,Language.Pick("Outside the scope of static analysis.", "Статический анализ этого не определяет."),null);
        }

        static readonly string[] LogMarkers = {"vendor-datadog-", "browser-intake-us5-datadoghq.com", "/api/v2/rum",
            "/api/event_logging/", "ingest.sentry.io", "[sentry]", "[growthbook]", "statsigapi.net",
            "api-iam.intercom.io", "/v1/traces","/v1/logs","crashReporter"};
        static readonly Regex Imports = new Regex(@"import\{([^}]{1,30000})\}from""\./([^""/]{1,150}\.js)""", RegexOptions.Compiled);
        static readonly Regex Wrapper = new Regex(@"(?:var|let|const) ([\w$]+)=[\w$]+\(([\w$]+),[\w$]+\.O11Y_INTERNALS\)",RegexOptions.Compiled);
        static readonly Regex Setting = new Regex(@"(sessionSampleRate|sessionReplaySampleRate|trackUserInteractions|trackLongTasks|trackResources|trackViewsManually|trackingConsent|defaultPrivacyLevel):(![01]|true|false|\d+|""mask""|""granted""|""not-granted""|[\w$]+)", RegexOptions.Compiled);
        readonly List<Tuple<string,string>> candidates = new List<Tuple<string,string>>();
        readonly Dictionary<string,Regex> calls = new Dictionary<string,Regex>();

        public static string Locate()
        {
            using (var packages = Registry.CurrentUser.OpenSubKey(@"Software\Classes\Local Settings\Software\Microsoft\Windows\CurrentVersion\AppModel\Repository\Packages"))
            {
                if (packages != null)
                foreach (string key in packages.GetSubKeyNames().Where(k=>Regex.IsMatch(k,@"^Claude_\d+\.\d+\.\d+\.\d+_[^\\]+__pzs8sxrjxfjjc$")).OrderByDescending(k=>new Version(k.Split('_')[1])))
                using (var package = packages.OpenSubKey(key))
                {
                    string folder = package == null ? null : package.GetValue("PackageRootFolder") as string;
                    if (Local(folder) && File.Exists(Path.Combine(folder,@"app\resources\app.asar")))
                        return Path.Combine(folder,@"app\resources");
                }
            }
            string local = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"AnthropicClaude");
            if (Directory.Exists(local))
            foreach (string app in Directory.GetDirectories(local,"app-*").OrderByDescending(Directory.GetLastWriteTimeUtc))
                if (File.Exists(Path.Combine(app,@"resources\app.asar"))) return Path.Combine(app,"resources");
            return null;
        }

        public static bool Local(string path)
        {
            return path!=null && Regex.IsMatch(path,@"^[a-zA-Z]:[\\/]") &&
                new DriveInfo(path.Substring(0,1)).DriveType==DriveType.Fixed;
        }

        public void Run(string folder, bool logs)
        {
            if (!Local(folder)) throw new InvalidDataException();
            Match version = Regex.Match(folder,@"(?:Claude_|app-)(\d+(?:\.\d+){2,3})");
            if (version.Success) Version=version.Groups[1].Value;
            foreach (string name in new[]{"ion-dist.asar","app.asar"})
            {
                string path=Path.Combine(folder,name);
                if (!File.Exists(path)) { Notes.Add(name+Language.Pick(" unavailable. Coverage is incomplete.", " недоступен. Покрытие неполное.")); continue; }
                var archive=new Archive();
                archive.Read(path,(file,s)=>Scan(name,file,s));
                Archives.Add(archive);
                if (archive.Skipped>0) Notes.Add(name+Language.Pick(": unpacked or oversized JS files skipped — ", ": пропущено JS-файлов вне архива или свыше лимита — ")+archive.Skipped);
            }
            if (!Archives.Any(a=>a.Modules>0)) throw new InvalidDataException();
            Resolve();
            candidates.Clear();
            if (!Exact) Notes.Add(Language.Pick("Web archive missing or different from the 19.9903.1.0 reference. Check the counts separately.", "Хеш веб-части отличается от образца 19.9903.1.0 или архив недоступен. Числа требуют отдельной сверки."));
            if (!BindingFound) Notes.Add(Language.Pick("RUM wrapper not recognized. Linked call count unknown.", "Обёртка RUM не распознана. Число связанных вызовов неизвестно."));
            if (logs) CheckLogs();
            else Notes.Add(Language.Pick("Logs were not checked.", "Журналы не проверялись."));
            Checklist(true,logs);
        }

        void Scan(string archive,string file,string s)
        {
            foreach (var rule in Rules)
            foreach (string marker in rule.Value)
            {
                if (!s.Contains(marker)) continue;
                if (!Hits.ContainsKey(rule.Key)) Hits[rule.Key]=new SortedSet<string>();
                string module=Path.GetFileName(file);
                if (!Regex.IsMatch(module,@"^[A-Za-z0-9._-]{1,120}$")) module="JS";
                Hits[rule.Key].Add(marker+"  ·  "+archive+" / "+module);
            }
            if (archive!="ion-dist.asar") return;
            if (s.Contains(".O11Y_INTERNALS") || s.Contains("az(\"") || (s.Contains("import{") && s.Contains("shared-")))
                candidates.Add(Tuple.Create(file,s));
            int pos=s.IndexOf("site:\"us5.datadoghq.com\"",StringComparison.Ordinal);
            if (pos>=0)
            {
                string block=s.Substring(pos,Math.Min(800,s.Length-pos));
                if (block.Contains("service:\"claude-ai\"") && block.Contains("sessionSampleRate:"))
                foreach (Match setting in Setting.Matches(block))
                {
                    string value=setting.Groups[2].Value;
                    if (value=="!0") value="true";
                    if (value=="!1") value="false";
                    if (setting.Groups[1].Value=="trackingConsent" && !value.StartsWith("\"")) value=Language.Pick("computed at runtime", "вычисляется");
                    Fields.Add(setting.Groups[1].Value+" = "+value);
                }
            }
            if (s.Contains(".setUser({id:") && s.Contains(".account.uuid"))
            foreach (Match user in Regex.Matches(s,@"\.setUser\(\{id:[^{}]{1,400}\}"))
            {
                if (!user.Value.Contains(".account.uuid")) continue;
                foreach(string field in new[]{"account.uuid","install_id","organization_id:","plan:","org_type:"})
                    if (user.Value.Contains(field)) Fields.Add("setUser · "+field.TrimEnd(':'));
            }
            if (s.Contains("anthropic-consent-preferences")) Fields.Add(Language.Pick("Analytics preferences · anthropic-consent-preferences", "Предпочтения аналитики · anthropic-consent-preferences"));
            if (s.Contains("setTrackingConsent(")) Fields.Add(Language.Pick("Consent update · setTrackingConsent", "Смена согласия · setTrackingConsent"));
            if (s.Contains("datadog-rum\":{toggleKey:\"disableEssentialTelemetry\""))
                Fields.Add(Language.Pick("datadog-rum · Essential endpoint label (3p settings)", "datadog-rum · метка Essential в схеме направлений (настройки 3p)"));
            if (s.Contains("Changed by Anthropic: @datadog/browser-rum-core@"))
            {
                Match ver=Regex.Match(s,@"@datadog/browser-rum-core@(\d+\.\d+\.\d+)");
                if(ver.Success) Fields.Add("Browser RUM SDK · "+ver.Groups[1].Value);
            }
        }

        void Count(string s,string alias,SortedDictionary<string,int> counts)
        {
            if (!s.Contains(alias+"(\"")) return;
            if (!calls.ContainsKey(alias))
                calls[alias]=new Regex(@"(?<![\w$.])"+Regex.Escape(alias)+@"\(""([a-zA-Z0-9._-]{1,160})""\s*[,)]");
            foreach (Match m in calls[alias].Matches(s))
            {
                string key=m.Groups[1].Value;
                int value;
                counts.TryGetValue(key,out value);
                counts[key]=value+1;
            }
        }

        void Resolve()
        {
            var wrappers=new Dictionary<string,string>();
            foreach (var item in candidates)
            {
                string file=Path.GetFileName(item.Item1), s=item.Item2;
                if (file.StartsWith("index-") || file.StartsWith("shared-")) Count(s,"az",Literal);
                if (!s.Contains(".O11Y_INTERNALS") || !s.Contains(".addAction(")) continue;
                foreach(Match m in Wrapper.Matches(s))
                {
                    int function=s.IndexOf("function "+m.Groups[2].Value+"(",StringComparison.Ordinal);
                    if (function<0 || !s.Substring(function,Math.Min(3000,s.Length-function)).Contains(".addAction(")) continue;
                    wrappers[item.Item1]=m.Groups[1].Value;
                }
            }
            BindingFound=wrappers.Count>0;
            if (!BindingFound) return;
            foreach (var item in candidates)
            {
                string s=item.Item2;
                var aliases=new HashSet<string>();
                if (wrappers.ContainsKey(item.Item1)) aliases.Add(wrappers[item.Item1]);
                foreach(Match m in Imports.Matches(s))
                {
                    string symbol;
                    string path=item.Item1.Substring(0,item.Item1.LastIndexOf('/')+1)+m.Groups[2].Value;
                    if (!wrappers.TryGetValue(path,out symbol)) continue;
                    foreach (string binding in m.Groups[1].Value.Split(','))
                    {
                        string[] parts=binding.Trim().Split(new[]{" as "},StringSplitOptions.None);
                        if (parts[0]==symbol) aliases.Add(parts.Last());
                    }
                }
                foreach (string alias in aliases) Count(s,alias,Linked);
            }
        }

        void CheckLogs()
        {
            int read=0;
            string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),@"AppData\Local\Claude\logs");
            foreach (string file in logNames)
            try
            {
                using (var stream=new FileStream(Path.Combine(folder,file),FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete))
                {
                    stream.Position=Math.Max(0,stream.Length-4194304);
                    using(var input=new BinaryReader(stream))
                    {
                        string text=Encoding.UTF8.GetString(input.ReadBytes(4194304));
                        foreach (string marker in LogMarkers)
                            if (text.IndexOf(marker,StringComparison.OrdinalIgnoreCase)>=0) Logs.Add(file+" · "+marker);
                        readLogs.Add(file);
                        read++;
                    }
                }
            }
            catch (IOException) {}
            catch (UnauthorizedAccessException) {}
            Notes.Add(Language.Pick("Logs read: ", "Прочитано журналов: ")+read+Language.Pick(" of 2. Only the last 4 MiB of each. An error stack can also contain a match.", " из 2. Только последние 4 МиБ каждого. Совпадение могло возникнуть в стеке ошибки."));
        }
    }
}
