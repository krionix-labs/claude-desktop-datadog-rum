using System;
using System.Drawing;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Net;
using System.Web.Script.Serialization;

namespace Krionix
{
    static class Report
    {
        static Report() {}
        public static readonly string Limit=Language.Pick("This scan checks local code. Actual transmission, payloads, consent state and disclosure remain unverified.", "Проверены признаки в локальном коде. Передача, её содержимое, состояние согласия и факт утечки не установлены.");
        public static string Markers(Inspector.Check item)
        {
            var lines=new List<string>();
            if (item.Found.Length>0) lines.Add(Language.Pick("Detected: ", "Обнаружено: ")+String.Join(", ",item.Found));
            if (item.Missing.Length>0) lines.Add(Language.Pick("No matches: ", "Без совпадений: ")+String.Join(", ",item.Missing));
            if (item.Status==Inspector.Unchecked && item.Markers.Length>0)
            {
                lines.Add(Language.Pick("Markers to check: ", "Метки для поиска: ")+String.Join(", ",item.Markers));
            }
            return lines.Count==0 ? item.Comment : String.Join("\r\n",lines);
        }
        public static string Summary(Inspector r)
        {
            return "Claude Desktop  "+r.Version+"    ·    "+r.Archives.Sum(a=>a.Modules)+Language.Pick(" JS modules\r\n", " JS-модулей\r\n")+
                (r.Exact?Language.Pick("Web archive matches the research sample.", "Веб-архив совпал с образцом исследования."):Language.Pick("Reference comparison is limited.", "Сравнение с образцом ограничено."))+
                "\r\n\r\n"+Limit+"\r\n\r\n"+
                Language.Pick("Event names in index / shared modules: ", "Имена по методике статьи (index / shared): ")+r.Literal.Count+Language.Pick("   ·   call sites: ", "   ·   мест вызова: ")+r.Literal.Values.Sum()+
                Language.Pick("\r\nCandidates linked by import: ", "\r\nКандидаты с проверкой импортов: ")+(r.BindingFound?r.Linked.Count+Language.Pick("   ·   call sites: ", "   ·   мест вызова: ")+r.Linked.Values.Sum():Language.Pick("unknown", "не определено"))+
                Language.Pick("\r\nThe second count includes additional files. Both counts describe code, not observed activity.\r\n\r\n", "\r\nВторой подсчёт учитывает и другие файлы. Оба результата отражают код, а не действия пользователя.\r\n\r\n")+
                String.Join("\r\n",r.Notes);
        }
        public static string Services(Inspector r)
        {
            return Language.Pick("Matches may come from libraries, settings or lists of permitted domains. Establishing actual data processing requires separate evidence.\r\n\r\n", "Совпадение может относиться к библиотеке, настройке или перечню разрешённых адресов. Участие сервиса в обработке данных требует отдельной проверки.\r\n\r\n")+
                (r.Hits.Count==0?Language.Pick("No known markers found.", "Известные маркеры не найдены."):String.Join("\r\n\r\n",r.Hits.Select(x=>x.Key+"\r\n"+String.Join("\r\n",x.Value))));
        }
        public static string Context(Inspector r)
        {
            return Language.Pick("These are field names in code. Profile values were not extracted. The mode determines whether account.uuid or install_id applies. A rate of 100 covers eligible sessions.\r\n\r\n", "Поля в коде. Значения из профиля не извлекались. Выбор account.uuid или install_id зависит от режима. Показатель 100 относится к допущенным сессиям.\r\n\r\n")+
                (r.Fields.Count==0?Language.Pick("No recognized settings.", "Знакомый формат не найден."):String.Join("\r\n",r.Fields))+
                Language.Pick("\r\n\r\nLog markers\r\n", "\r\n\r\nМаркеры в журналах\r\n")+(r.Logs.Count>0?String.Join("\r\n",r.Logs):Language.Pick("No results.", "Нет результатов."))+
                "\r\n\r\nSHA-256\r\n"+String.Join("\r\n",r.Archives.Select(a=>a.Name+"\r\n"+a.Hash));
        }
        public static string Events(Inspector r)
        {
            return Language.Pick("Left column: original count. Right column: import-aware count. A dash means no match under that rule.\r\n\r\n", "Слева — число мест вызова по исходной методике, справа — по импортам. Прочерк означает отсутствие совпадений по данному правилу.\r\n\r\n")+
                String.Join("\r\n",r.Literal.Keys.Union(r.Linked.Keys).OrderBy(x=>x,StringComparer.Ordinal).Select(k=>
                  String.Format("{0,3}  {1,3}   {2}",r.Literal.ContainsKey(k)?r.Literal[k].ToString():"–",r.Linked.ContainsKey(k)?r.Linked[k].ToString():"–",k)));
        }
        public static string Html(Inspector r)
        {
            var html=new StringBuilder("<!doctype html><html lang="+Language.Pick("en","ru")+"><meta charset=utf-8><meta name=viewport content='width=device-width, initial-scale=1'><meta http-equiv=Content-Security-Policy content=\"default-src 'none'; style-src 'unsafe-inline'\"><title>Claude Telemetry Inspector</title><style>body{margin:4% auto;padding:0 5%;max-width:880px;font:17px/1.5 'Segoe UI',sans-serif;color:#142e38}h2{border-top:1px solid #aac;padding-top:1em;color:#006658}pre{white-space:pre-wrap;overflow-wrap:anywhere;font:inherit}pre:last-of-type{font:14px/1.6 monospace}</style><h1>Claude Telemetry Inspector</h1>");
            html.Append(Language.Pick("<h2>All checks</h2><p>A match in code or logs alone cannot establish that data was sent.</p>", "<h2>Все проверки</h2><p>Совпадение в коде или журнале само по себе не подтверждает передачу данных.</p>"));
            foreach(var check in r.Checks)
            {
                html.Append("<section style='overflow-wrap:anywhere;border-bottom:1px solid #ccc;padding:12px 0'><b>")
                    .Append(WebUtility.HtmlEncode(check.Name)).Append(" — ").Append(check.Status).Append("</b><br>")
                    .Append(WebUtility.HtmlEncode(check.Comment));
                if(check.Markers.Length>0)
                    html.Append("<div style='white-space:pre-line'>").Append(WebUtility.HtmlEncode(Markers(check))).Append("</div>");
                html.Append("</section>");
            }
            string[] headings={Language.Pick("Summary", "Сводка"),Language.Pick("Services and channels", "Сервисы и каналы"),Language.Pick("Context and logs", "Контекст и журналы"),Language.Pick("Events", "События")};
            string[] sections={Summary(r),Services(r),Context(r),Events(r)};
            for(int i=0;i<sections.Length;i++)
                html.Append("<h2>"+headings[i]+"</h2><pre>"+WebUtility.HtmlEncode(sections[i])+"</pre>");
            return html.Append("</html>").ToString();
        }
    }

    class Window : Form
    {
        readonly Button scan=new Button {Text=Language.Pick("Scan", "Проверить"),AutoSize=true};
        readonly Button browse=new Button {Text=Language.Pick("Choose archive…", "Выбрать архив…"),AutoSize=true};
        readonly Button save=new Button {Text=Language.Pick("Save report…", "Сохранить отчёт…"),Enabled=false,AutoSize=true};
        readonly CheckBox logs=new CheckBox {Text=Language.Pick("Check markers in two Claude logs", "Искать маркеры в двух журналах Claude"),AutoSize=true};
        readonly TabControl tabs=new TabControl {Dock=DockStyle.Fill};
        Inspector result;
        string folder;
        public Window()
        {
            Text=Inspector.Title+"  ·  krionix";
            Font=new Font("Segoe UI",10);
            MinimumSize=new Size(655,510);
            ClientSize=new Size(960,740);
            StartPosition=FormStartPosition.CenterScreen;
            Padding=new Padding(16);
            var actions=new FlowLayoutPanel {AutoSize=true,Dock=DockStyle.Top,Padding=new Padding(0,4,0,10)};
            actions.Controls.AddRange(new Control[]{scan,browse,save});
            logs.Dock=DockStyle.Top;
            var heading=new Label {Text=Language.Pick("Claude Desktop telemetry", "Телеметрия Claude Desktop"),AutoSize=true,Dock=DockStyle.Top,Font=new Font("Segoe UI",18,FontStyle.Bold),ForeColor=Color.FromArgb(0,95,85)};
            Controls.Add(tabs);
            Controls.Add(actions);
            Controls.Add(logs);
            Controls.Add(heading);
            Page(Language.Pick("Get started", "Как начать"),Language.Pick("Select Scan to find the installed Claude Desktop package and inspect its local archives. Claude can stay closed.\r\n\r\nIf detection fails, choose app.asar or ion-dist.asar in the resources folder. The scanner checks both archives in that folder.\r\n\r\nOptionally search main.log and claude.ai-web.log for fixed markers. Logs may contain personal data. Only predefined markers appear in the report.\r\n\r\nThe scan runs locally. Save a report if you wish. Network traffic is outside the scope of this scan.", "Нажмите «Проверить». Программа сама найдёт установленный Claude Desktop и прочитает его локальные архивы. Запускать Claude не нужно.\r\n\r\nЕсли автоопределение не сработало, выберите app.asar или ion-dist.asar в папке resources. Будут проверены оба архива из этой папки.\r\n\r\nПо желанию можно искать фиксированные метки в main.log и claude.ai-web.log. В журналы могут попадать личные данные. В отчёт включаются только заранее заданные метки.\r\n\r\nПрограмма работает локально. Отчёт сохраняется по вашему выбору. Сетевой обмен приложения не измеряется."));
            var initial=new Inspector();
            initial.Checklist(false,false);
            ChecklistPage(initial);
            browse.Click+=delegate {
                using(var dialog=new OpenFileDialog{Filter=Language.Pick("Claude archives|app.asar;ion-dist.asar", "Архивы Claude|app.asar;ion-dist.asar"),CheckFileExists=true})
                if(dialog.ShowDialog()==DialogResult.OK)
                {
                    folder=Path.GetDirectoryName(dialog.FileName);
                    logs.Checked=false;
                    logs.Enabled=false;
                    scan.Text=Language.Pick("Scan selection", "Проверить выбор");
                    Begin();
                }
            };
            scan.Click+=delegate {Begin();};
            save.Click+=delegate {
                using(var dialog=new SaveFileDialog {Filter=Language.Pick("HTML report|*.html|JSON data|*.json", "Отчёт HTML|*.html|Данные JSON|*.json"),FileName="Claude-Telemetry",OverwritePrompt=true})
                if(dialog.ShowDialog()==DialogResult.OK)
                try { File.WriteAllText(dialog.FileName,dialog.FilterIndex==1?Report.Html(result):Program.Json(result),new UTF8Encoding(false)); }
                catch(Exception) {MessageBox.Show(Language.Pick("Could not save the file. Choose a writable folder.", "Не удалось сохранить файл. Выберите доступную папку."));}
            };
        }
        void ChecklistPage(Inspector inspector)
        {
            var page = new TabPage(Language.Pick("All checks", "Все проверки")) {BackColor=Color.White, Padding=new Padding(8)};
            var grid = new DataGridView {
                Dock=DockStyle.Fill, ReadOnly=true, AllowUserToAddRows=false, AllowUserToDeleteRows=false,
                AllowUserToResizeRows=false, RowHeadersVisible=false, MultiSelect=false,
                SelectionMode=DataGridViewSelectionMode.FullRowSelect, BackgroundColor=Color.White,
                BorderStyle=BorderStyle.None, CellBorderStyle=DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor=Color.FromArgb(224,231,234), AutoSizeRowsMode=DataGridViewAutoSizeRowsMode.AllCells,
                ColumnHeadersHeight=32,
                AccessibleName=Language.Pick("Telemetry check results", "Результаты проверки телеметрии")
            };
            grid.ColumnHeadersDefaultCellStyle.Padding=new Padding(4,0,4,0);
            grid.ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.DefaultCellStyle.Padding=new Padding(5,6,5,6);
            grid.DefaultCellStyle.WrapMode=DataGridViewTriState.True;
            grid.DefaultCellStyle.SelectionBackColor=Color.FromArgb(215,237,245);
            grid.DefaultCellStyle.SelectionForeColor=Color.FromArgb(15,46,61);
            grid.AlternatingRowsDefaultCellStyle.BackColor=Color.FromArgb(246,249,250);
            grid.Columns.Add("name",Language.Pick("Check", "Что проверяем"));
            grid.Columns.Add("status",Language.Pick("Result", "Результат"));
            grid.Columns.Add("comment",Language.Pick("Details", "Комментарий"));
            grid.Columns[0].FillWeight=34;
            grid.Columns[0].MinimumWidth=180;
            grid.Columns[1].FillWeight=21;
            grid.Columns[1].MinimumWidth=142;
            grid.Columns[2].FillWeight=45;
            grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
            grid.Columns[1].DefaultCellStyle.Font=new Font(Font,FontStyle.Bold);
            var detail=new TextBox {Dock=DockStyle.Bottom,Height=78,Multiline=true,ReadOnly=true,
                ScrollBars=ScrollBars.Vertical,BackColor=Color.White,AccessibleName=Language.Pick("Search markers", "Проверяемые метки")};
            var filter=new ComboBox {DropDownStyle=ComboBoxStyle.DropDownList,Width=205,AccessibleName=Language.Pick("Filter by result", "Фильтр по результату")};
            string[] states={Language.Pick("All checks", "Все проверки"),Inspector.Found,Inspector.Absent,Inspector.Partial,Inspector.Unchecked};
            foreach(string state in states)
            {
                int count=inspector.Checks.Count(x=>state==states[0] || x.Status==state);
                filter.Items.Add(state+" ("+count+")");
            }
            var toolbar=new FlowLayoutPanel {AutoSize=true,Dock=DockStyle.Top,Padding=new Padding(0,0,0,5)};
            toolbar.Controls.Add(filter);
            toolbar.Controls.Add(new Label {AutoSize=true,Margin=new Padding(8,7,0,0),Text=Language.Pick("Select a row to see its markers.", "Выберите строку, чтобы увидеть метки.")});
            grid.CurrentCellChanged+=delegate {
                var item=grid.CurrentRow==null ? null : grid.CurrentRow.Tag as Inspector.Check;
                detail.Text=item==null ? "" : Report.Markers(item);
            };
            filter.SelectedIndexChanged+=delegate {
                grid.Rows.Clear();
                detail.Clear();
                foreach(var check in inspector.Checks)
                {
                    if(filter.SelectedIndex>0 && check.Status!=states[filter.SelectedIndex]) continue;
                    int index=grid.Rows.Add(check.Name,check.Status,check.Comment);
                    var row=grid.Rows[index];
                    row.Tag=check;
                    row.Cells[1].Style.ForeColor=check.Status==Inspector.Found ? Color.Teal :
                        check.Status==Inspector.Partial ? Color.SaddleBrown : Color.FromArgb(66,81,98);
                }
                if(grid.Rows.Count>0)
                {
                    grid.CurrentCell=grid.Rows[0].Cells[0];
                    detail.Text=Report.Markers((Inspector.Check)grid.Rows[0].Tag);
                }
                else detail.Text=Language.Pick("No checks match this filter.", "Проверок с таким результатом нет.");
            };
            page.Controls.Add(grid);
            page.Controls.Add(detail);
            page.Controls.Add(toolbar);
            page.Controls.Add(new Label {Dock=DockStyle.Top,AutoSize=true,MaximumSize=new Size(550,0),
                Text=Language.Pick("Results refer to markers in code or logs. A match alone cannot establish transmission.", "Результат относится к признаку в коде или журнале. Совпадение само по себе не подтверждает отправку данных."),Padding=new Padding(2,0,0,5)});
            tabs.TabPages.Add(page);
            filter.SelectedIndex=0;
        }
        void Page(string name,string text)
        {
            var page=new TabPage(name);
            page.Controls.Add(new TextBox {Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,Dock=DockStyle.Fill,Text=text,BackColor=Color.White,Font=new Font(name==Language.Pick("Events", "События")?"Consolas":"Segoe UI",11)});
            tabs.TabPages.Add(page);
            if (tabs.TabCount==1) tabs.SelectedIndex=0;
        }
        async void Begin()
        {
            save.Enabled=scan.Enabled=browse.Enabled=logs.Enabled=false;
            bool includeLogs=logs.Checked;
            while(tabs.TabCount>0) tabs.TabPages[0].Dispose();
            Page(Language.Pick("Scanning", "Проверка"),Language.Pick("Reading archives and checking modules. This may take a few minutes…", "Читаю архивы и сверяю модули. Это может занять несколько минут…"));
            try
            {
                result=await Task.Run(()=> {
                    var r=new Inspector();
                    string path=folder??Inspector.Locate();
                    if(path==null) throw new DirectoryNotFoundException();
                    r.Run(path,includeLogs);
                    return r;
                });
                tabs.TabPages[0].Dispose();
                ChecklistPage(result);
                Page(Language.Pick("Summary", "Сводка"),Report.Summary(result));
                Page(Language.Pick("Locations", "Где найдено"),Report.Services(result));
                Page(Language.Pick("Context", "Контекст"),Report.Context(result));
                Page(Language.Pick("Events", "События"),Report.Events(result));
                save.Enabled=true;
            }
            catch(Exception)
            {
                tabs.TabPages[0].Dispose();
                var pending=new Inspector();
                pending.Checklist(false,false);
                ChecklistPage(pending);
                Page(Language.Pick("Scan incomplete", "Проверка не завершена"),Language.Pick("Could not locate or read a supported Claude Desktop package. Choose a local archive and check its format and integrity. An incomplete scan cannot establish the absence of telemetry.", "Не удалось найти или прочитать поддерживаемый пакет Claude Desktop. Выберите доступную локальную папку через «Выбрать архив». Проверьте формат и целостность файлов. Отсутствие результата ничего не говорит о телеметрии."));
                tabs.SelectedIndex=tabs.TabCount-1;
            }
            scan.Enabled=browse.Enabled=true;
            logs.Enabled=folder==null;
        }
    }

    static class Program
    {
        public static string Json(Inspector r)
        {
            return new JavaScriptSerializer {MaxJsonLength=32000000}.Serialize(new {Format=1,Scope=Report.Limit,Result=r});
        }
        [STAThread]
        static int Main(string[] args)
        {
            if (args.Length > 0 && (args[0] == "--en" || args[0] == "--ru"))
            {
                Language.Russian = args[0] == "--ru";
                args = args.Skip(1).ToArray();
            }
            if(args.Length==0)
            {
                Application.EnableVisualStyles();
                Application.Run(new Window());
                return 0;
            }
            if(args.Length<2 || args.Length>3 || args[0]!="--json") return 2;
            try
            {
                var report=new Inspector();
                report.Run(args.Length==3?args[2]:Inspector.Locate(),false);
                using(var output=new FileStream(args[1],FileMode.CreateNew,FileAccess.Write))
                using(var writer=new StreamWriter(output,new UTF8Encoding(false))) writer.Write(Json(report));
                return 0;
            }
            catch(Exception) { return 1; }
        }
    }
}
