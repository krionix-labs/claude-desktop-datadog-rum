# Event catalog

[Report](report.md) · [All 17 fields in CSV](events_catalog.csv) · [Import-aware reference](../tools/reference.csv) · [Русский](../research/events_catalog.md)

Each row describes source code. Counts refer to call sites. Attribute keys are visible in the code, while inferred categories and triggers may be incomplete. For example, an object spread can supply additional fields. The CSV keeps all original rows in order.

The 161-name sample includes a known collision in shared-3. Its local az calls reportSpan. The separate import-aware search finds 423 candidates and overlaps 42 names in the other-handler group. Do not add these groups together. See [methods](method.md).

## 161 names in the original sample

| Name or expression | Binding | Sites | Explicit keys | Scenario |
|---|---|---:|---|---|
| app.bootstrap_held_strings_reask | az | 1 | cause | inferred from name, exact trigger unknown |
| app.ccd_scheduled_task_intake_drained | az | 1 | delivered; dropped_aged; dropped_other_scope; dropped_overflow | inferred from name, exact trigger unknown |
| app.ccd_scheduled_task_intake_expired | az | 1 | dropped_overflow; queued | inferred from name, exact trigger unknown |
| app.ccd_scheduled_task_unacked_other_scope | az | 1 | — | inferred from name, exact trigger unknown |
| app.ccd_sync_entry_too_large | az | 1 | size; synced_list | inferred from name, exact trigger unknown |
| app.ccd_sync_org_marker_not_written | az | 1 | — | inferred from name, exact trigger unknown |
| app.ccd_sync_owner_marker_not_written | az | 1 | — | inferred from name, exact trigger unknown |
| app.ccd_sync_pending_flag_dropped | az | 1 | at; reason; synced_list | inferred from name, exact trigger unknown |
| app.ccd_sync_upload_refused | az | 1 | lists; status; synced_lists | inferred from name, exact trigger unknown |
| app.cf_challenge_redirect | az | 1 | request_kind | inferred from name, exact trigger unknown |
| app.chunk_import_healed | az | 1 | ...; n); repeat | inferred from name, exact trigger unknown |
| app.chunk_reload_held | az | 1 | held | inferred from name, exact trigger unknown |
| app.consent_desktop_launch_read | az | 2 | outcome; surface; after_failure | desktop consent read at startup |
| app.document_gutted | az | 1 | — | inferred from name, exact trigger unknown |
| app.error_report_dropped | az | 1 | — | inferred from name, exact trigger unknown |
| app.frame_mode_restore | az | 1 | — | inferred from name, exact trigger unknown |
| app.gated_import_load | az | 1 | ...; emit_trigger; entry_prior_fetch; first_load; gate; import_outcome; l.also_fetch); l.preload); loader_started_at_ms; page_seen; priming_engine | inferred from name, exact trigger unknown |
| app.inline_chunk_recovered | az | 1 | ...; Date.now()-o)]; n.ctx); recovered_by; recovered_from; retry_index; since_failure | inferred from name, exact trigger unknown |
| app.mutation_settled | az | 1 | ...; at_press; endpoint; first_write; method; nth_since_press; optimistic; outcome; press_kind; press_to_mutate_ms; press_to_settled_ms; retried; rolled_back; sample_rate; was_hidden | inferred from name, exact trigger unknown |
| app.query_read_released_unanswered | az | 1 | late_calls | inferred from name, exact trigger unknown |
| app.quick_entry_dropped | az | 1 | handler_stopped_loading; reason | inferred from name, exact trigger unknown |
| app.resilient_mount_settled | az | 1 | ...; failed_attempts; outcome; preload_entry_id; preload_last_outcome; preload_tier; prime_fetch_outcome; unloading; visibility_state | inferred from name, exact trigger unknown |
| app.rum_exit | az | 1 | kind; beacon_bytes; one_upload; page_age_ms; deflated_batches | RUM exit diagnostics |
| app.rum_intake | az | 1 | trigger; page_age_ms; intake_requests; intake_requests_first_party; intake_requests_direct; events; events_view; events_action; events_error; events_resource; events_long_task; events_vital; events_other; event_chars_mean; deflated_batches; deflated_raw_bytes; deflated_bytes | RUM intake diagnostics |
| app.rum_intake_fallback | az | 1 | trigger; status; page_age_ms | RUM intake fallback |
| app.settings_chunk_reload_clicked | az | 1 | — | inferred from name, exact trigger unknown |
| app.small_pages_left | az | 1 | moved; reason | inferred from name, exact trigger unknown |
| artifacts.blank_start_first_send | az | 1 | runtime | inferred from name, exact trigger unknown |
| artifacts.recents_row_act | az | 2 | ...; act; full_width | inferred from name, exact trigger unknown |
| artifacts.recents_rows_shown | az | 1 | — | inferred from name, exact trigger unknown |
| artifacts.rename_follow | az | 1 | outcome; replaced_title_origin | inferred from name, exact trigger unknown |
| auth.bootstrap_sign_in_again | az | 1 | step | inferred from name, exact trigger unknown |
| auth.bound_session_enroll | az | 1 | outcome | inferred from name, exact trigger unknown |
| auth.bound_session_proof_check | az | 1 | outcome | inferred from name, exact trigger unknown |
| auth.confirmed_account_replace_refused | az | 1 | — | inferred from name, exact trigger unknown |
| auth.cross_account_draft_writes_refused | az | 1 | reason | draft write refused (inferred) |
| auth.cross_account_write_refused | az | 1 | check; method | inferred from name, exact trigger unknown |
| auth.device_binding_retry | az | 1 | ...; wait_ms | inferred from name, exact trigger unknown |
| auth.device_binding_retry_result | az | 1 | ...; refused_again; status | inferred from name, exact trigger unknown |
| auth.device_login_return | az | 1 | result | inferred from name, exact trigger unknown |
| auth.forced_logout | az | 1 | <dynamic:M>; error_code; status; endpoint; method; HQa(...) additional fields | forced logout |
| auth.fresh_sign_in_key_enroll | az | 1 | lacks; outcome | inferred from name, exact trigger unknown |
| auth.left_after_sign_out_in_other_tab | az | 1 | hidden | inferred from name, exact trigger unknown |
| auth.login_ready_account_known | az | 1 | ...; 0); cross_document; known_at_ready; submit_stamped; variant; wait_ms | inferred from name, exact trigger unknown |
| auth.logout_stood_aside | az | 1 | at | inferred from name, exact trigger unknown |
| auth.pending_legal_acceptance | az | 1 | outcome; source; note_timed; hold | pending legal acceptance |
| auth.settle_accountless | az | 1 | ...; endpoint; method; org_scoped; place; saved_org_cookie | inferred from name, exact trigger unknown |
| auth.settle_retry | az | 1 | ... | inferred from name, exact trigger unknown |
| auth.settle_retry_declined | az | 1 | attempts; method; reason; resent_without_session_marker | inferred from name, exact trigger unknown |
| auth.settle_retry_exhausted | az | 1 | ...; attempts | inferred from name, exact trigger unknown |
| auth.settle_retry_recovered | az | 1 | ...; attempts | inferred from name, exact trigger unknown |
| auth.step_up_reattest | az | 1 | outcome; source | inferred from name, exact trigger unknown |
| chat.add_menu_shown | az | 1 | by; first | inferred from name, exact trigger unknown |
| chat.code_stream_render | az | 1 | ...; end_reason; engine; engine_at_start; engine_changed; hidden_at_emit; highlighted; language; line_count; live_stream; live_stream_any; loaf_supported; plain_update_count; sample_rate; stream_ms; surface; text_len; text_len_at_start; text_repr; two_byte_lines; update_count; was_hidden_any | inferred from name, exact trigger unknown |
| chat.completion_push_tree_refetch | az | 1 | ... | inferred from name, exact trigger unknown |
| chat.composer_file_delete_kept | az | 1 | conversation_uuid; file_uuid; holder | inferred from name, exact trigger unknown |
| chat.composer_typing_latency | az | 1 | <dynamic:X1 flush object>; streaming_* (bucket counts); observed_count; sum_ms; worst_duration_ms; worst_is_streaming; worst_input_delay_ms; worst_processing_ms; worst_presentation_delay_ms; worst_press_ms; submit_observed_count; submit_max_ms; composition_observed_count; composition_sum_ms; composition_worst_duration_ms; keydown_count; composition_keydown_count; over_bound_count; window_index; window_start_ms | typing in composer |
| chat.conversation_search.results | az | 1 | variant; result_count; zero_results | conversation search |
| chat.create_stash_refused | az | 1 | ... | inferred from name, exact trigger unknown |
| chat.create_stash_stamp_accepted | az | 1 | — | inferred from name, exact trigger unknown |
| chat.deleted_upload_dropped | az | 1 | at; n_dropped | inferred from name, exact trigger unknown |
| chat.direct_filestore_report_missed | az | 1 | end | inferred from name, exact trigger unknown |
| chat.direct_filestore_upload | az | 2 | ...; cleanup; error_kind; http_status; prepare_ms; result; step; stored_bytes; upload_ms | inferred from name, exact trigger unknown |
| chat.disk_copy_dropped_on_crash | az | 2 | chat_backend; store_kind | inferred from name, exact trigger unknown |
| chat.draft_stale_upload | az | 4 | at_hydrate; n_blocked; n_foreign; n_reupload; n_revived; n_sent_as_is; reason | inferred from name, exact trigger unknown |
| chat.failed_send_restore_withdraw | az | 1 | conversation_uuid; message_id; outcome | inferred from name, exact trigger unknown |
| chat.formatter_wait | az | 2 | — | inferred from name, exact trigger unknown |
| chat.heic_conversion | az | 1 | outcome | inferred from name, exact trigger unknown |
| chat.highlight_engine_client | az | 1 | outcome | inferred from name, exact trigger unknown |
| chat.hub_first_send_hand_back | az | 1 | forgotten; sends; step | inferred from name, exact trigger unknown |
| chat.media_check_refused | az | 1 | outcome; source | inferred from name, exact trigger unknown |
| chat.mutation_network_retry | az | 3 | action; status | inferred from name, exact trigger unknown |
| chat.mutation_network_retry_result | az | 4 | action; recovered | inferred from name, exact trigger unknown |
| chat.perceived_first_answer_token | az | 1 | <dynamic:cJp(t)>; chat.* ( selective ); session_type; chat_backend; tab_age_ms; tab_age_bucket; message_count; conversation_size_bucket; Dv(backend,conversation_uuid) | first perceived token |
| chat.perceived_time_to_first_token | az | 1 | — | inferred from name, exact trigger unknown |
| chat.refused_send_files | az | 1 | n_reupload; n_dropped | file rejection or reupload on send |
| chat.sandbox_copy_delete_failed | az | 1 | error_name; file_uuid | inferred from name, exact trigger unknown |
| chat.send_held_for_failed_files | az | 2 | button; chord; file_count; retry_offered | inferred from name, exact trigger unknown |
| chat.send_waited_for_attach | az | 1 | outcome | waiting for attachments |
| chat.send_waited_for_dictation | az | 1 | ...; edited_during_hold; outcome; t); taken_back_by | inferred from name, exact trigger unknown |
| chat.slash_menu_late_rows | az | 1 | flag_at_opening | inferred from name, exact trigger unknown |
| chat.time_to_first_token | az | 1 | — | inferred from name, exact trigger unknown |
| chat.transparent_send_dropped | az | 2 | reason | inferred from name, exact trigger unknown |
| chat.untyped_send | az | 1 | text_formatting; why | inferred from name, exact trigger unknown |
| chat.verify_device_press | az | 2 | late; outcome | inferred from name, exact trigger unknown |
| claudeai.chat.draft.late_hydration_reconciled | az | 1 | ...; composer_arm; outcome; persisted_block_count | inferred from name, exact trigger unknown |
| claudeai.language.auto_switched | az | 1 | — | inferred from name, exact trigger unknown |
| claudeai.lucky_horizon.opened | az | 1 | ... | inferred from name, exact trigger unknown |
| client.enterprise_org_switch_loop_stopped | az | 1 | — | inferred from name, exact trigger unknown |
| code.channel_message_sign_outcome | az | 1 | ...; outcome | inferred from name, exact trigger unknown |
| code.channel_send_keepalive_fallback | az | 1 | recovered | inferred from name, exact trigger unknown |
| code.pending_project_request_refused | az | 1 | — | inferred from name, exact trigger unknown |
| code.project_create_form_reopened | az | 1 | — | inferred from name, exact trigger unknown |
| code.session.init_breakdown | az | 1 | — | inferred from name, exact trigger unknown |
| code.session.perceived_first_answer_token | az | 1 | — | inferred from name, exact trigger unknown |
| code.session.spawn_breakdown | az | 1 | — | inferred from name, exact trigger unknown |
| code.session.time_to_first_token | az | 1 | — | inferred from name, exact trigger unknown |
| cowork.attachment_flagged_at_attach | az | 1 | ...; final_status; recovered; status | inferred from name, exact trigger unknown |
| cowork.device_roster_request | az | 1 | ...; bound_here; cause; dot; focused; idle; own_link_continuity_window_ms; own_link_vouched; poll_interval_ms; push_active; reader; roster_age_ms; sample_rate; seat | inferred from name, exact trigger unknown |
| cowork.local_start_org_settings_unread | az | 1 | reason | inferred from name, exact trigger unknown |
| cowork.remote_backend_changed | az | 1 | from; source; to | inferred from name, exact trigger unknown |
| cowork.remote_opt_out | az | 1 | from; source; to | inferred from name, exact trigger unknown |
| cowork.session_route_redirect | az | 1 | ... | inferred from name, exact trigger unknown |
| cowork.stale_session_banner_click | az | 1 | component; source | inferred from name, exact trigger unknown |
| cowork.stale_session_banner_shown | az | 2 | component; source | inferred from name, exact trigger unknown |
| cowork.start_unloaded | az | 1 | outcome; phase | inferred from name, exact trigger unknown |
| cowork.task_chrome_off_shown | az | 1 | — | inferred from name, exact trigger unknown |
| i18n.first_paint_direction | az | 1 | dir_at_first_paint; first_render_dir; locale | inferred from name, exact trigger unknown |
| i18n.intl_locale_data | az | 1 | ...; fallback_locale; locale; outcome; trigger | inferred from name, exact trigger unknown |
| i18n.locale_copy_map.unknown_key | az | 1 | — | inferred from name, exact trigger unknown |
| mcp.local_servers_settled | az | 1 | failed; failed_by_timeout; first_on_page; servers; settle_ms | inferred from name, exact trigger unknown |
| o11y.rum_worker_degraded | az | 1 | — | inferred from name, exact trigger unknown |
| page.bfcache_navigation | az | 1 | navigation_type | inferred from name, exact trigger unknown |
| page.bfcache_not_restored | az | 1 | reasons | inferred from name, exact trigger unknown |
| page.bfcache_restore | az | 1 | — | inferred from name, exact trigger unknown |
| page.chat_host_hold | az | 1 | ...; after_late_swap; delivery_pending_at_ms; delivery_status_at_end; hidden_ms; hold_end_at_ms; hold_start_at_ms; late_swap_armed; outcome; resident_at_end; route; runtime_installed_at_ms; send_pending | inferred from name, exact trigger unknown |
| page.chat_host_kept_classic | az | 1 | create_entry_point; reason; route | inferred from name, exact trigger unknown |
| page.chat_host_late_swap | az | 1 | ...; account_present; awaited_bootstrap; bootstrap_fetch_status; bootstrap_fetch_status_when_armed; bootstrap_fresh; delivery_status_when_armed; hidden_ms; kept_for_embedded_frame_in_view; outcome; pointer_on_embedded_frame; read_only; reason; route; touch_input; touched | inferred from name, exact trigger unknown |
| page.chat_host_load_recovery | az | 1 | classic_reason; failed_part; recovery; route; send_pending; surface | inferred from name, exact trigger unknown |
| page.client_health_reload_on_nav | az | 2 | directive; holds; moment; outcome; reload_unsafe_state | inferred from name, exact trigger unknown |
| page.code_session_list_ready | az | 1 | — | inferred from name, exact trigger unknown |
| page.code_session_open_tail_diag | az | 1 | — | inferred from name, exact trigger unknown |
| page.code_session_open_time | az | 1 | — | inferred from name, exact trigger unknown |
| page.content_ready | az | 2 | auth_page; duration_ms; hidden_at_load; variant; visibility_state | inferred from name, exact trigger unknown |
| page.conversation_store_wipe | az | 1 | on_at_load; on_in_document; populated; reason; scope | inferred from name, exact trigger unknown |
| page.document_delivery | az | 1 | — | inferred from name, exact trigger unknown |
| page.entry_evaluation | az | 1 | ...; dom_interactive_ms; startup_js_last_end_ms | inferred from name, exact trigger unknown |
| page.find_in_page | az | 1 | trigger; is_first_search; match_count_bucket; find_surface; in_rendered_window; conversation_size_bucket; painted_ms; highlight_rule_inserted; sample_rate; duration_ms | find on page |
| page.hub_delivery_load_recovery | az | 1 | ...; decline_reason; failed_part; recovery; surface; visit_age_ms | inferred from name, exact trigger unknown |
| page.interaction_histogram | az | 1 | ... | inferred from name, exact trigger unknown |
| page.landing_pieces_wait | az | 1 | longest_ms; outcome; pieces; wait_ms | inferred from name, exact trigger unknown |
| page.late_parts_before_first_render | az | 2 | asked_ahead; from_saved_answer; outcome; start; wait; wait_ms | inferred from name, exact trigger unknown |
| page.lazy_mount_wait | az | 1 | ... | inferred from name, exact trigger unknown |
| page.lifecycle_cls | az | 1 | largest_shift_region; navigation_type; page_age_ms; report_id; report_seq; value | inferred from name, exact trigger unknown |
| page.lifecycle_inp | az | 1 | ...; value | inferred from name, exact trigger unknown |
| page.link_presses | az | 1 | ...; deferral; emit_trigger; pending | inferred from name, exact trigger unknown |
| page.members_list_ready | az | 1 | — | inferred from name, exact trigger unknown |
| page.messages_route_outcome | az | 1 | ...; arrival; handed_over; outcome | inferred from name, exact trigger unknown |
| page.messages_slow_load | az | 3 | ended; link; step; waits_on | inferred from name, exact trigger unknown |
| page.new_chat_send_ready | az | 1 | ...; chat_backend; target | inferred from name, exact trigger unknown |
| page.not_found | az | 3 | kind; n?.pathname??i.pathname); pathname; t.toLocation.pathname) | inferred from name, exact trigger unknown |
| page.press_first | az | 1 | — | inferred from name, exact trigger unknown |
| page.product_switch_wait | az | 1 | ...; chunk_state; outcome; press_stamped | inferred from name, exact trigger unknown |
| page.project_conversations_ready | az | 1 | — | project chat list loading |
| page.renderer_memory | az | 1 | ... | inferred from name, exact trigger unknown |
| page.root_entry_parity_verdict | az | 1 | ...; root_entry_parity_verdict; typed_text_discarded; typed_text_kept | inferred from name, exact trigger unknown |
| page.route_stall_notice | az | 1 | chunk_load_tag; nav_kind; step; to_path | inferred from name, exact trigger unknown |
| page.route_transition_window | az | 1 | ...; reason; render_starts | inferred from name, exact trigger unknown |
| page.rq_cache_persist | az | 1 | ...; reason; result; sample_rate | inferred from name, exact trigger unknown |
| page.rq_cache_restore | az | 1 | cache_hit; idb_read_ms; read_timed_out; restore_mode; restore_verdict | inferred from name, exact trigger unknown |
| page.rq_cache_yield_settled | az | 1 | outcome | inferred from name, exact trigger unknown |
| page.settings_route_open | az | 1 | open_path; section; was_hidden | opening settings |
| page.sidebar_code_recents_settled | az | 1 | ...; bucket_order_changed; buckets_at_first_render; code_column_at_load; emit_trigger; first_render_ms; local_paths_pending_at_first_render; local_paths_tracked; observed_ms; regroup_commits; regrouped; rekeyed_local_rows; rekeyed_rows; rekeyed_rows_moved; rows_appeared; rows_at_first_render; rows_removed; was_hidden | inferred from name, exact trigger unknown |
| page.sidebar_recents_painted | az | 1 | ...; 0); code_live_layer; e; held; kind; recents_collapsed; recents_painted_ms; recents_painted_since_activation_ms; recents_source; sidebar_body_deferred; sidebar_collapsed; t); was_hidden; was_hidden_since_activation | inferred from name, exact trigger unknown |
| page.signin_cls | az | 1 | ...; 101; 11; 251]; 31; 51; [; [1; ]); cls_band | inferred from name, exact trigger unknown |
| page.signin_inp | az | 1 | ...; 10; 201; 301; 501]; 50]; [; [151; [2; ]); event_buffer_full; inp_band; interaction_band; interaction_type | inferred from name, exact trigger unknown |
| page.signin_lcp | az | 1 | ...; first_contentful_paint; login_assigned_arm; login_form_painted_ms; login_submit_live_ms; time_to_first_byte; value | inferred from name, exact trigger unknown |
| page.stale_entry_reload | az | 1 | ...; clock_suspect; cy(vi.NEXT_PUBLIC_BUILD_ID)); discarded_age_ms; discarded_nav_type; i.ageMs); i.at; trigger | inferred from name, exact trigger unknown |
| page.static_composer_swap | az | 1 | ... | inferred from name, exact trigger unknown |
| page.submit_waited_for_mount | az | 1 | disposition; held_by; outcome; refused_reason; target_kind; wait_ms | inferred from name, exact trigger unknown |
| page.surface_arm_ended | az | 1 | 6e4)); left_wait; navigation_type; reason; route; sample_rate; surface; trigger; visible_ms; was_hidden | inferred from name, exact trigger unknown |

## 18 dynamic expressions

| Name or expression | Binding | Sites | Explicit keys | Scenario |
|---|---|---:|---|---|
| &lt;dynamic&gt; RS | az | 1 | — | unknown |
| &lt;dynamic&gt; &#96;${e.name}_loaf&#96; | az | 1 | — | unknown |
| &lt;dynamic&gt; wR | az | 1 | — | unknown |
| &lt;dynamic&gt; e | az | 1 | — | unknown |
| &lt;dynamic&gt; i | az | 1 | — | unknown |
| &lt;dynamic&gt; e | az | 1 | — | unknown |
| &lt;dynamic&gt; e | az | 1 | — | unknown |
| &lt;dynamic&gt; e | az | 1 | — | unknown |
| &lt;dynamic&gt; e | az | 1 | — | unknown |
| &lt;dynamic&gt; wR | az | 1 | — | unknown |
| &lt;dynamic&gt; e | az | 1 | — | unknown |
| &lt;dynamic&gt; e | az | 1 | — | unknown |
| &lt;dynamic&gt; e | az | 1 | — | unknown |
| &lt;dynamic&gt; e | az | 1 | — | unknown |
| &lt;dynamic&gt; Yn | az | 1 | — | unknown |
| &lt;dynamic&gt; e | az | 1 | — | unknown |
| &lt;dynamic&gt; g | az | 1 | — | unknown |
| &lt;dynamic&gt; t | az | 1 | — | unknown |

## 162 names from other handlers

| Name or expression | Binding | Sites | Explicit keys | Scenario |
|---|---|---:|---|---|
| app.bootstrap | T3 | 3 | — | unknown |
| app.ccd_sync_later_row_refused | _u | 1 | — | unknown |
| app.chunk_cache_heal | iH | 2 | — | unknown |
| app.crash_unseen | b5 | 1 | — | unknown |
| app.crash_unseen_shown | b5 | 1 | — | unknown |
| app.idle_queue_boot_latch | RZ | 1 | — | unknown |
| app.kept_document_reload | zh | 3 | — | unknown |
| app.opened_after_org_switch | Egv | 1 | — | unknown |
| app.preload_entry_failure | Qk | 1 | — | unknown |
| app.preload_prime | RZ | 1 | — | unknown |
| app.react_task_late | t | 1 | — | unknown |
| app.unseen_import_prime | RZ | 2 | — | unknown |
| artifacts.view_context_text_fallback | RZ | 1 | — | unknown |
| atm.dedupe_suppressed | o | 1 | — | unknown |
| atm.destination_unmapped | o | 2 | — | unknown |
| auth.account_mismatch_409 | G9 | 1 | — | unknown |
| auth.account_switch_ready | G9 | 1 | — | unknown |
| auth.bfcache_restore_guard | iH | 1 | — | unknown |
| auth.cross_account_draft_scrub | RZ | 2 | — | unknown |
| auth.device_binding_key_heal_offered | RZ | 1 | — | unknown |
| auth.device_key_forgotten | RZ | 1 | — | unknown |
| auth.login | a | 1 | — | unknown |
| auth.login_press | iH | 1 | — | unknown |
| auth.login_ready | iH | 1 | — | unknown |
| auth.login_rule_came_late | zh | 1 | — | unknown |
| auth.login_submit | iH | 1 | — | unknown |
| auth.session_expired | G9 | 1 | — | unknown |
| auth.signup | a | 1 | — | unknown |
| auth.trusted_device_enroll_failed | RZ | 1 | — | unknown |
| auth.trusted_device_enroll_keyless | RZ | 1 | — | unknown |
| cds.confirmation_skipped | bA | 1 | — | unknown |
| channel.message_id | Dr | 1 | — | unknown |
| channel.thread_root_id | Dr | 1 | — | unknown |
| chat.composer | Fr; SR; tK | 3 | — | unknown |
| chat.composer_enter_before_hydration | MO | 1 | — | unknown |
| chat.file_drop_by_handle | b5 | 1 | — | unknown |
| chat.file_drop_named_by_folder | b5 | 1 | — | unknown |
| chat.hub_access_refusal_refetch | RZ | 1 | — | unknown |
| chat.send_ended_before_first_token | Zm | 1 | — | unknown |
| chat.transcript | WIy | 1 | — | unknown |
| claudeai.chat.draft.owner | FG | 1 | — | unknown |
| claudeai.chat.draft.put_back_from_copy | cf | 1 | — | unknown |
| claudeai.chat.draft.read_gave_up | cf | 1 | — | unknown |
| claudeai.chat.draft.restore_deferral_resolved | FG | 2 | — | unknown |
| claudeai.chat.draft.unsent_words_saved_again | FG | 1 | — | unknown |
| claudeai.chat.draft.words_at_leave | FG | 1 | — | unknown |
| claudeai.chat.message_queue.auto_sent | W | 2 | — | unknown |
| claudeai.chat.message_queue.cancelled | W | 1 | — | unknown |
| claudeai.chat.message_queue.capped | W | 2 | — | unknown |
| claudeai.chat.message_queue.discarded | W | 1 | — | unknown |
| claudeai.chat.message_queue.folded_on_rehydrate | cf | 1 | — | unknown |
| claudeai.chat.message_queue.folder_wait_timed_out | W | 1 | — | unknown |
| claudeai.chat.message_queue.left_with_held | W | 1 | — | unknown |
| claudeai.chat.message_queue.not_sent | W | 1 | — | unknown |
| claudeai.chat.message_queue.queued | W | 3 | — | unknown |
| claudeai.chat.message_queue.requeued | W | 1 | — | unknown |
| claudeai.chat.message_queue.returned_to_editor | W | 7 | — | unknown |
| claudeai.chat.message_queue.sent_now | W | 1 | — | unknown |
| claudeai.code.session.first_text | U4 | 1 | — | unknown |
| claudeai.code.split_pane.opened | r5 | 1 | — | unknown |
| claudeai.cowork.auto_default_notice.acknowledged | c | 1 | — | unknown |
| claudeai.cowork.auto_default_notice.save_failed | c | 1 | — | unknown |
| claudeai.cowork.auto_default_notice.send_refused | c | 1 | — | unknown |
| claudeai.cowork.auto_default_notice.shown | c | 1 | — | unknown |
| claudeai.cowork.auto_default_notice.shown_over_manual | c | 1 | — | unknown |
| claudeai.epitaxy.cli_resume.list_failed | r5 | 1 | — | unknown |
| claudeai.epitaxy.composer.element_notes_restored | r5 | 1 | — | unknown |
| claudeai.epitaxy.grouping.archived | r5 | 1 | — | unknown |
| claudeai.epitaxy.grouping.create_entry_clicked | r5 | 1 | — | unknown |
| claudeai.epitaxy.grouping.created | r5 | 1 | — | unknown |
| claudeai.epitaxy.grouping.cx_goal_updated | r5 | 1 | — | unknown |
| claudeai.epitaxy.grouping.deleted | r5 | 1 | — | unknown |
| claudeai.epitaxy.grouping.joined | r5 | 1 | — | unknown |
| claudeai.epitaxy.grouping.left | r5 | 1 | — | unknown |
| claudeai.epitaxy.grouping.majestic_starlight | r5 | 1 | — | unknown |
| claudeai.epitaxy.grouping.member_added | r5 | 1 | — | unknown |
| claudeai.epitaxy.grouping.member_removed | r5 | 1 | — | unknown |
| claudeai.epitaxy.grouping.paused | r5 | 1 | — | unknown |
| claudeai.epitaxy.grouping.renamed | r5 | 1 | — | unknown |
| claudeai.epitaxy.grouping.resumed | r5 | 1 | — | unknown |
| claudeai.epitaxy.grouping.session_imported | r5 | 1 | — | unknown |
| claudeai.epitaxy.grouping.sidebar_mark_shown | r5 | 1 | — | unknown |
| claudeai.epitaxy.grouping.unarchived | r5 | 1 | — | unknown |
| claudeai.epitaxy.sidebar.archive_shortcut | r5 | 1 | — | unknown |
| claudeai.epitaxy.sidebar.session_hover_card_opened | r5 | 1 | — | unknown |
| claudeai.epitaxy.sidebar.slow_list_shown | ZTq | 1 | — | unknown |
| claudeai.epitaxy.sidebar.slow_list_stuck | ZTq | 1 | — | unknown |
| claudeai.epitaxy.sidebar.view_all_clicked | r5 | 1 | — | unknown |
| claudeai.epitaxy.tool_approval.withheld | r5 | 2 | — | unknown |
| claudeai.epitaxy.transcript.pressure_evict | r5 | 1 | — | unknown |
| claudeai.mcp.analytics_connector_unchecked | RZ | 1 | — | unknown |
| claudeai.mcp.auth.local_server_refused | Qk | 1 | — | unknown |
| claudeai.mcp.rum_connector_records_withheld | RZ | 1 | — | unknown |
| claudeai.notification.clicked | ps | 1 | — | unknown |
| claudeai.perf.interaction_histogram | LG7 | 1 | — | unknown |
| claudeai.perf.interaction_slow_draw | fr | 1 | — | unknown |
| claudeai.perf.paint_steps_draw | bA | 1 | — | unknown |
| code.send_keepalive_fallback | RZ | 1 | — | unknown |
| code.session_status_unknown | b5 | 1 | — | unknown |
| composer.plus_menu.humming_crayon.shown | ZNZ | 1 | — | unknown |
| connectors.catalog_parse | Mc | 1 | — | unknown |
| cookies.analytics | o; s | 2 | — | unknown |
| cookies.marketing | o; s | 2 | — | unknown |
| cowork.attachment_gate_blocked | b5 | 1 | — | unknown |
| cowork.device_lost_key_reenroll | b5 | 1 | — | unknown |
| cowork.device_register_kept_late | b5 | 1 | — | unknown |
| cowork.file_attach_lane_send | LG | 1 | — | unknown |
| cowork.file_attach_pick_time_saved | LG | 1 | — | unknown |
| cowork.file_attach_pick_to_stage | LG | 1 | — | unknown |
| cowork.pending_message_no_account | iH | 1 | — | unknown |
| home.composer.tab_select.shown | lH | 1 | — | unknown |
| home.sidebar.dispatch_row.shown | ZNZ | 1 | — | unknown |
| home.sidebar.pinned_show_more | pc | 1 | — | unknown |
| home.sidebar.projects_show_more | pc | 1 | — | unknown |
| home.top | WIy | 3 | — | unknown |
| mcp.bootstrap_failed_list_rebootstrap | Qk | 1 | — | unknown |
| mcp.bootstrap_shed_lift_rebootstrap | Qk | 1 | — | unknown |
| mcp.bootstrap_stream_bounded | Qk | 2 | — | unknown |
| mcp.elicitation_dialog | Qk | 1 | — | unknown |
| mcp.incomplete_list_refetch | Qk | 1 | — | unknown |
| office_addin_finish_setup_guide.v2 | CL; TO; jq | 9 | — | unknown |
| page.boot_settle_graph | iH | 1 | — | unknown |
| page.chat_host_attach | Wq | 1 | — | unknown |
| page.chat_static_composer_ended | MO | 1 | — | unknown |
| page.chat_static_composer_load | Egv | 1 | — | unknown |
| page.composer_remount | Wq; xA | 2 | — | unknown |
| page.content_regressed | zh | 1 | — | unknown |
| page.inp | o | 1 | — | unknown |
| page.layout_shifts | RZ | 1 | — | unknown |
| page.layout_shifts_view | RZ | 1 | — | unknown |
| page.lcp | o | 1 | — | unknown |
| page.overlay_open | Qk; iw | 2 | — | unknown |
| page.preload_fired | Qk | 1 | — | unknown |
| page.route_chunk_mount | iw | 1 | — | unknown |
| page.route_stability | zh | 1 | — | unknown |
| page.soft_nav_cls | o | 1 | — | unknown |
| page.soft_nav_inp | o | 1 | — | unknown |
| page.soft_nav_lcp | o | 1 | — | unknown |
| page.soft_navigation | o | 1 | — | unknown |
| page.stale_entry_reload_declined | zh | 1 | — | unknown |
| page.static_composer_discarded | FG | 1 | — | unknown |
| page.static_composer_kept_box_ended | FG | 1 | — | unknown |
| page.static_composer_kept_text_given_back | FG | 1 | — | unknown |
| ranch.rc_link | kh | 1 | — | unknown |
| ranch.rc_shown | Sk; Tr | 2 | — | unknown |
| ranch.sn_dismissed | kh | 1 | — | unknown |
| ranch.sn_link | kh | 1 | — | unknown |
| settings.pages | KU | 1 | — | unknown |
| voice.dictation.late_words | bz | 1 | — | unknown |
| voice.screen_wake_lock | bz | 1 | — | unknown |
| voice.session.cancelled | bz | 1 | — | unknown |
| voice.session.ended_before_connect | bz | 1 | — | unknown |
| voice.session.mic_probe | bz | 1 | — | unknown |
| voice.ui.degraded_banner_shown | bz | 1 | — | unknown |
| voice.ui.degraded_banner_suppressed | bz | 1 | — | unknown |
| voice.ui.mic_settings_press | bz | 1 | — | unknown |
| web.anchored | SR; W$t; WIy | 5 | — | unknown |
| web.desktop.code_upgrade_hint | i | 1 | — | unknown |
| web.modal | SR; WIy; lD | 10 | — | unknown |
| web.sidebar | SR; W$t; WIy; fn | 6 | — | unknown |
| web.sidebar.list | SR | 1 | — | unknown |
| web.toast | WIy | 2 | — | unknown |
