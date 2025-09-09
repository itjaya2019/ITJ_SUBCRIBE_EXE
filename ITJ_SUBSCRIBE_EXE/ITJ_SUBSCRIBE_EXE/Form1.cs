using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ITJ_SUBSCRIBE_EXE
{
    public partial class Form1 : Form
    {
        #region Initial File
        public string database = "";
        public String sAppPath = Application.StartupPath;
        public Boolean readSucc = false;

        // dbconnection
        public String GBLSERVER;
        public String GBLUID;
        public String GBLPWD;
        public String GBLDB;
        public String GBLDB2;
        public String GBLPORT;
        public String GBLLOGDB;
        public int GBLTIMEOUT = 300;

        // default
        public int GBLMAXREC;
        public int GBLEXEINTERVAL;
        public int GBLRETRYTIME;
        public string IS_RUNNING_FLAG;
        public static string IS_POOL = "Y";
        public int NOWTIMEINTERVAL = 0;

        // exe_attribute
        public string exe_title;
        public static string programe_task;

        // task_tab
        public string SYNC_EXPIRE_STATUS_TAB = "";
        public string SEND_EMAIL_7DAYS_TAB = "";
        public string SEND_EMAIL_1DAYS_TAB = "";
        public string SYNC_PAYMENT_STATUS_TAB = "";

        // task_execute_interval
        public int SYNC_EXPIRE_STATUS_EXEINTERVAL = 0;
        public int SEND_EMAIL_7DAYS_EXEINTERVAL = 0;
        public int SEND_EMAIL_1DAYS_EXEINTERVAL = 0;
        public int SYNC_PAYMENT_STATUS_EXEINTERVAL = 0;

        #endregion 

        #region Initial FilenotifyBox Variable
        public int x = 500;
        public String message = "Important Notice";
        public String message2 = "Task Is Running On Background";
        //public String logmonth = DateTime.Now.ToString("yyyy-MM");
        //public String errlogmonth = DateTime.Now.ToString("yyyy-MM")+"_ErrorLog";
        public String interfacefolname = "InterfaceFile";
        #endregion

        #region SYNC_EXPIRE_STATUS
        public Boolean manualStop1 = false;
        public Boolean sync_expire_status_button_Clicked = false;
        #endregion

        #region SEND_EMAIL_7DAYS
        public Boolean manualStop2 = false;
        public Boolean send_email_7days_button_Clicked = false;
        #endregion

        #region SEND_EMAIL_1DAYS
        public Boolean manualStop3 = false;
        public Boolean send_email_1days_button_Clicked = false;
        #endregion

        #region SYNC_PAYMENT_STATUS
        public Boolean manualStop4 = false;
        public Boolean sync_payment_status_button_Clicked = false;
        #endregion


        #region Return_response
        public class Return_response
        {
            public Boolean status { get; set; }
            public string message { get; set; }
        }
        #endregion

        #region Check_can_execute_jobject_content
        public class Check_can_execute_jobject_content
        {
            public Boolean return_status { get; set; }
            public string return_message { get; set; }
            public string interval_type { get; set; }
            public int interval_value { get; set; }
        }
        #endregion

        #region Check_can_execute_child_jobject_content
        public class Check_can_execute_child_jobject_content
        {
            public Boolean return_status { get; set; }
            public string file_path { get; set; }
            public string file_name { get; set; }
            public string file_extension { get; set; }
            public string child_task_guid { get; set; }
        }
        #endregion

        static async Task<string> GetURI(Uri u)
        {
            var response = string.Empty;
            try
            {
                using (var client = new HttpClient())
                {
                    HttpResponseMessage result = await client.GetAsync(u);
                    if (result.IsSuccessStatusCode)
                    {
                        response = await result.Content.ReadAsStringAsync();
                    }
                    else
                    {
                        response = "{\"status\":false,\"error\":\"connection_lost\",\"message\":\"Connection Lost\"}";
                    }
                }
            }
            catch
            {
                response = "{\"status\":false,\"error\":\"connection_lost\",\"message\":\"Connection Lost\"}";
            }
            return response;
        }

        static async Task<string> PostURI(Uri u, HttpContent c)
        {
            var response = string.Empty;
            try
            {
                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromMinutes(60);
                    HttpResponseMessage result = await client.PostAsync(u, c);
                    if (result.IsSuccessStatusCode)
                    {
                        //response = result.StatusCode.ToString();
                        response = await result.Content.ReadAsStringAsync();
                        /*Console.WriteLine(response);
                        Console.WriteLine("1");*/
                    }
                    else
                    {
                        /*Console.WriteLine(result);*/
                        response = "{\"status\":false,\"error\":\"connection_lost\",\"message\":\"Connection Lost\"}";
                        /*Console.WriteLine("2");*/
                    }
                }
            }
            catch
            {
                response = "{\"status\":false,\"error\":\"connection_lost\",\"message\":\"Connection Lost\"}";
                /*Console.WriteLine("3");*/
            }
            return response;
        }

        private Boolean ReadInitialVariable()
        {
            sync_expire_status_textbox.AppendText("Loading ini...\r\n");
            send_email_7days_textbox.AppendText("Loading ini...\r\n");
            send_email_1days_textbox.AppendText("Loading ini...\r\n");

            sAppPath = Application.StartupPath;
            String filename = sAppPath + "\\INIT.ini";
            System.Diagnostics.Debug.WriteLine(filename);

            if (System.IO.File.Exists(filename))
            {
                try
                {
                    IniFile ini = new IniFile(sAppPath + "\\INIT.ini");
                    //(key,section)
                    //localvariable

                    // dbconnection
                    GBLSERVER = ini.Read("GBLSERVER", "dbconnection").Trim();
                    GBLUID = ini.Read("GBLUID", "dbconnection").Trim();
                    GBLPWD = ini.Read("GBLPWD", "dbconnection").Trim();
                    GBLDB = ini.Read("GBLDB", "dbconnection").Trim();
                    GBLPORT = ini.Read("GBLPORT", "dbconnection").Trim();
                    GBLLOGDB = ini.Read("GBLLOGDB", "dbconnection").Trim();
                    GBLTIMEOUT = Convert.ToInt32(ini.Read("GBLTIMEOUT", "dbconnection").Trim());

                    // default
                    GBLMAXREC = int.Parse(ini.Read("GBLMAXREC", "default").Trim());
                    GBLEXEINTERVAL = int.Parse(ini.Read("EXECUTE_INTERVAL", "default").Trim());
                    GBLRETRYTIME = int.Parse(ini.Read("HIT_ERROR_RETRY_TIME", "default").Trim());
                    IS_POOL = ini.Read("IS_POOL", "default").Trim();
                    NOWTIMEINTERVAL = Convert.ToInt32(ini.Read("NOWTIMEINTERVAL", "default").Trim());

                    // exe_attribute
                    exe_title = ini.Read("exe_title", "exe_attribute").Trim();
                    programe_task = ini.Read("programe_task", "exe_attribute").Trim();

                    // task_tab
                    SYNC_EXPIRE_STATUS_TAB = ini.Read("SYNC_EXPIRE_STATUS_TAB", "task_tab").Trim();
                    SEND_EMAIL_7DAYS_TAB = ini.Read("SEND_EMAIL_7DAYS_TAB", "task_tab").Trim();
                    SEND_EMAIL_1DAYS_TAB = ini.Read("SEND_EMAIL_1DAYS_TAB", "task_tab").Trim();
                    SYNC_PAYMENT_STATUS_TAB = ini.Read("SYNC_PAYMENT_STATUS_TAB", "task_tab").Trim();

                    // task_execute_interval
                    SYNC_EXPIRE_STATUS_EXEINTERVAL = Convert.ToInt32(ini.Read("SYNC_EXPIRE_STATUS_EXEINTERVAL", "task_execute_interval").Trim());
                    SEND_EMAIL_7DAYS_EXEINTERVAL = Convert.ToInt32(ini.Read("SEND_EMAIL_7DAYS_EXEINTERVAL", "task_execute_interval").Trim());
                    SEND_EMAIL_1DAYS_EXEINTERVAL = Convert.ToInt32(ini.Read("SEND_EMAIL_1DAYS_EXEINTERVAL", "task_execute_interval").Trim());
                    SYNC_PAYMENT_STATUS_EXEINTERVAL = Convert.ToInt32(ini.Read("SYNC_PAYMENT_STATUS_EXEINTERVAL", "task_execute_interval").Trim());

                    if (String.IsNullOrEmpty(GBLDB) || String.IsNullOrWhiteSpace(GBLDB))
                    {

                    }
                    else
                    {
                        database = GBLDB;
                    }

                    if (String.IsNullOrEmpty(ini.Read("IS_RUNNING_FLAG", "default").Trim()) || String.IsNullOrWhiteSpace(ini.Read("IS_RUNNING_FLAG ", "default").Trim()))
                    {
                        IS_RUNNING_FLAG = "";
                    }
                    else
                    {
                        IS_RUNNING_FLAG = ini.Read("IS_RUNNING_FLAG", "default").Trim();
                    }

                    #region QA
                    this.Text = exe_title;
                    this.notifyIcon1.Text = exe_title;
                    if (String.IsNullOrEmpty(GBLPWD) || String.IsNullOrWhiteSpace(GBLPWD))
                    {
                        GBLPWD = "masterkey";
                    }

                    if (String.IsNullOrEmpty(GBLPORT) || String.IsNullOrWhiteSpace(GBLPORT))
                    {
                        GBLPORT = "";
                    }
                    //else
                    //{
                    //    GBLPORT = GBLPORT;
                    //}
                    #endregion 

                    sync_expire_status_textbox.AppendText("Load successfully\r\n");
                    sync_expire_status_textbox.AppendText("\n");
                    readSucc = true;
                }
                catch (Exception fe)
                {
                    sync_expire_status_textbox.AppendText("Failed to read ini file\r\n");
                    sync_expire_status_textbox.AppendText(fe.Message.ToString() + "\r\n");
                    readSucc = false;
                }
            }
            else
            {
                sync_expire_status_textbox.AppendText("Failed to read INI file\n\n");
                sync_expire_status_textbox.AppendText("\n");
                MessageBox.Show("Unable to locate " + filename);
                sync_expire_status_textbox.AppendText("\n");
                readSucc = false;
            }

            return readSucc;
        }

        private void Application_close()
        {
            Application.Exit();
        }

        public string Mysqlconnectstring()
        {
            string d_port_string = "";
            string is_pool = "";
            //MySqlConnectionString = "Server=" + GBLSERVER + GBLPORT + ";" +
            //"Database=" + GBLDB + ";" +
            //"User Id=" + GBLUID + ";" +
            //"Password=" + GBLPWD + ";MultipleActiveResultSets=True;";
            if (GBLPORT == "" || GBLPORT == null)
            {
                d_port_string = "";
            }
            else
            {
                d_port_string = ";port=" + GBLPORT;
            }

            if (IS_POOL == "Y")
            {
                is_pool = "";
            }
            else
            {
                is_pool = "Pooling = false;";
            }

            string MySqlConnectionString = "server=" + GBLSERVER + d_port_string + ";userid=" + GBLUID + ";password=" + GBLPWD + ";database=" + GBLDB + ";" + is_pool;
            return MySqlConnectionString;
        }

        public string Call_uuid()
        {
            string mysqlconnectstring = Mysqlconnectstring();
            string database = GBLDB;
            string uuid = "";

            #region get_uuid
            using (var con_get_uuid = new MySqlConnection(mysqlconnectstring + "UseAffectedRows=True;convert zero datetime=True;"))
            {
                con_get_uuid.Open();

                string get_uuid = "SELECT REPLACE(UPPER(UUID()),'-','') AS uuid;";
                System.Diagnostics.Debug.WriteLine(get_uuid);
                using (var cmd_get_uuid = new MySqlCommand(get_uuid, con_get_uuid))
                {
                    //transaction_get_uuid = con_get_uuid.BeginTransaction();
                    //cmd_get_uuid.Parameters.AddWithValue("@execute_main_code", task_code);
                    using (var reader_get_uuid = cmd_get_uuid.ExecuteReader())
                    {
                        if (reader_get_uuid.HasRows)
                        {
                            while (reader_get_uuid.Read())
                            {
                                uuid = !reader_get_uuid.IsDBNull(reader_get_uuid.GetOrdinal("uuid")) ? reader_get_uuid.GetString(reader_get_uuid.GetOrdinal("uuid")) : "";
                            }
                        }
                    }
                    cmd_get_uuid.Parameters.Clear();

                }
                con_get_uuid.Close();
                con_get_uuid.Dispose();
            }
            #endregion

            return uuid;
        }

        public Boolean Error_log_general(string exception_message, string type, string controller)
        {
            StringBuilder sb_error_log = new StringBuilder();
            String sAppPath_error_log = Application.StartupPath + @"\Temp\EXE";
            string sFilePath_error_log = "";

            string day = DateTime.Now.ToString("yyyy-MM-dd");
            string only_day = DateTime.Now.ToString("dd");
            string datetime = DateTime.Now.ToString("yyyy-MM");
            string date_path = sAppPath_error_log + "/" + datetime + "/" + only_day;
            //string day_path = sAppPath_error_log + "/" + datetime+ "/" + only_day;

            if (!Directory.Exists(sAppPath_error_log))
            {
                Directory.CreateDirectory(sAppPath_error_log);
            }
            if (!Directory.Exists(date_path))
            {
                Directory.CreateDirectory(date_path);
            }
            sFilePath_error_log = Path.Combine(date_path, type + "_" + day + ".txt");
            if (!File.Exists(sFilePath_error_log))
            {
                File.Create(sFilePath_error_log).Dispose();
            }

            sb_error_log.AppendLine(DateTime.Now.ToString());
            //sb.AppendLine(value2.ToString());
            sb_error_log.AppendLine(controller);
            sb_error_log.AppendLine(exception_message);
            sb_error_log.AppendLine();
            File.AppendAllText(sFilePath_error_log, sb_error_log.ToString());
            sb_error_log.Clear();

            return true;
        }

        public string Get_mysql_now()
        {
            string mysqlconnectstring = Mysqlconnectstring();
            string database = GBLDB;
            string now = "";

            #region get_execute_main
            using (var con_get_execute_main = new MySqlConnection(mysqlconnectstring + "UseAffectedRows=True;convert zero datetime=True;"))
            {
                con_get_execute_main.Open();

                //string get_execute_main = "SELECT NOW() as now;";
                string get_execute_main = "SELECT DATE_ADD(NOW(),INTERVAL " + NOWTIMEINTERVAL + " MINUTE) as now;";
                System.Diagnostics.Debug.WriteLine(get_execute_main);
                using (var cmd_get_execute_main = new MySqlCommand(get_execute_main, con_get_execute_main))
                {
                    //transaction_get_execute_main = con_get_execute_main.BeginTransaction();

                    //cmd_get_execute_main.Parameters.AddWithValue("@execute_main_code", task_code);
                    using (var reader_get_execute_main = cmd_get_execute_main.ExecuteReader())
                    {
                        if (reader_get_execute_main.HasRows)
                        {
                            while (reader_get_execute_main.Read())
                            {
                                now = !reader_get_execute_main.IsDBNull(reader_get_execute_main.GetOrdinal("now")) ? reader_get_execute_main.GetDateTime(reader_get_execute_main.GetOrdinal("now")).ToString("yyyy-MM-dd HH:mm:ss") : Convert.ToDateTime("1001-01-01 00:00:00").ToString("yyyy-MM-dd HH:mm:ss");
                            }//close while
                        }//close if has rows
                    }//close reader
                    cmd_get_execute_main.Parameters.Clear();

                }

                con_get_execute_main.Close();
                con_get_execute_main.Dispose();
            }
            #endregion

            return now;
        }

        public JObject Check_can_execute(string code)
        {
            Check_can_execute_jobject_content response = new Check_can_execute_jobject_content();

            string mysqlconnectstring = Mysqlconnectstring();
            string database = GBLDB;

            string task_code = code;
            System.Diagnostics.Debug.WriteLine(task_code);

            #region variable
            string child_transaction_guid = "";
            int child_is_active = 0;
            string transaction_guid = "";
            string execute_main_code = "";
            string execute_main_description = "";
            string execute_main_remark = "";
            int is_active = 0;
            string start_date = "";
            string end_date = "";
            int is_start_end = 0;
            TimeSpan start_at = DateTime.Now.TimeOfDay;
            TimeSpan end_at = DateTime.Now.TimeOfDay;
            string interval_type = "";
            int interval_value = 0;
            int is_running = 0;
            string last_run = "";
            string next_run = "";
            string created_at = "";
            string created_by = "";
            string updated_at = "";
            string updated_by = "";
            string current_date = DateTime.Now.ToString("yyyy-MM-dd");
            string current_datetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            TimeSpan current_time = DateTime.Now.TimeOfDay;

            int stop_continue = 0;
            //int check_is_start_date = 0;
            //int check_start_date_reach = 0;
            //int check_end_date_reach = 0;
            int execute_main_record_count = 0;

            Boolean return_status = true;
            string return_message = "Successfully";

            int error_status = 0;
            string error_msg = "";
            #endregion

            #region get_execute_main
            try
            {
                using (var con_get_execute_main = new MySqlConnection(mysqlconnectstring + "UseAffectedRows=True;convert zero datetime=True;"))
                {
                    con_get_execute_main.Open();

                    string get_execute_main = "SELECT a.*,b.TRANSACTION_GUID as CHILD_TRANSACTION_GUID,b.IS_ACTIVE AS CHILD_IS_ACTIVE FROM " + database + ".EXECUTE_TASK_MAIN a LEFT JOIN " + database + ".EXECUTE_TASK_CHILD b ON a.TRANSACTION_GUID = b.MAIN_TRANSACTION_GUID WHERE a.EXECUTE_MAIN_CODE = @execute_main_code LIMIT 1;";
                    System.Diagnostics.Debug.WriteLine(get_execute_main);
                    using (var cmd_get_execute_main = new MySqlCommand(get_execute_main, con_get_execute_main))
                    {
                        //transaction_get_execute_main = con_get_execute_main.BeginTransaction();

                        cmd_get_execute_main.Parameters.AddWithValue("@execute_main_code", task_code);
                        using (var reader_get_execute_main = cmd_get_execute_main.ExecuteReader())
                        {
                            if (reader_get_execute_main.HasRows)
                            {
                                execute_main_record_count++;
                                while (reader_get_execute_main.Read())
                                {
                                    child_transaction_guid = !reader_get_execute_main.IsDBNull(reader_get_execute_main.GetOrdinal("CHILD_TRANSACTION_GUID")) ? reader_get_execute_main.GetString(reader_get_execute_main.GetOrdinal("CHILD_TRANSACTION_GUID")) : "";
                                    child_is_active = !reader_get_execute_main.IsDBNull(reader_get_execute_main.GetOrdinal("CHILD_IS_ACTIVE")) ? reader_get_execute_main.GetInt16(reader_get_execute_main.GetOrdinal("CHILD_IS_ACTIVE")) : 0;
                                    transaction_guid = !reader_get_execute_main.IsDBNull(reader_get_execute_main.GetOrdinal("TRANSACTION_GUID")) ? reader_get_execute_main.GetString(reader_get_execute_main.GetOrdinal("TRANSACTION_GUID")) : "";
                                    execute_main_code = !reader_get_execute_main.IsDBNull(reader_get_execute_main.GetOrdinal("EXECUTE_MAIN_CODE")) ? reader_get_execute_main.GetString(reader_get_execute_main.GetOrdinal("EXECUTE_MAIN_CODE")) : "";
                                    execute_main_description = !reader_get_execute_main.IsDBNull(reader_get_execute_main.GetOrdinal("EXECUTE_MAIN_DESCRIPTION")) ? reader_get_execute_main.GetString(reader_get_execute_main.GetOrdinal("EXECUTE_MAIN_DESCRIPTION")) : "";
                                    execute_main_remark = !reader_get_execute_main.IsDBNull(reader_get_execute_main.GetOrdinal("EXECUTE_MAIN_REMARK")) ? reader_get_execute_main.GetString(reader_get_execute_main.GetOrdinal("EXECUTE_MAIN_REMARK")) : "";
                                    is_active = !reader_get_execute_main.IsDBNull(reader_get_execute_main.GetOrdinal("IS_ACTIVE")) ? reader_get_execute_main.GetInt16(reader_get_execute_main.GetOrdinal("IS_ACTIVE")) : 0;
                                    start_date = !reader_get_execute_main.IsDBNull(reader_get_execute_main.GetOrdinal("START_DATE")) ? reader_get_execute_main.GetDateTime(reader_get_execute_main.GetOrdinal("START_DATE")).ToString("yyyy-MM-dd HH:mm:ss") : Convert.ToDateTime("1001-01-01 00:00:00").ToString("yyyy-MM-dd HH:mm:ss");
                                    end_date = !reader_get_execute_main.IsDBNull(reader_get_execute_main.GetOrdinal("END_DATE")) ? reader_get_execute_main.GetDateTime(reader_get_execute_main.GetOrdinal("END_DATE")).ToString("yyyy-MM-dd HH:mm:ss") : Convert.ToDateTime("1001-01-01 00:00:00").ToString("yyyy-MM-dd HH:mm:ss");
                                    is_start_end = !reader_get_execute_main.IsDBNull(reader_get_execute_main.GetOrdinal("IS_START_END")) ? reader_get_execute_main.GetInt16(reader_get_execute_main.GetOrdinal("IS_START_END")) : 0;
                                    start_at = !reader_get_execute_main.IsDBNull(reader_get_execute_main.GetOrdinal("START_AT")) ? reader_get_execute_main.GetTimeSpan(reader_get_execute_main.GetOrdinal("START_AT")) : DateTime.Now.TimeOfDay;
                                    end_at = !reader_get_execute_main.IsDBNull(reader_get_execute_main.GetOrdinal("END_AT")) ? reader_get_execute_main.GetTimeSpan(reader_get_execute_main.GetOrdinal("END_AT")) : DateTime.Now.TimeOfDay;
                                    interval_type = !reader_get_execute_main.IsDBNull(reader_get_execute_main.GetOrdinal("INTERVAL_TYPE")) ? reader_get_execute_main.GetString(reader_get_execute_main.GetOrdinal("INTERVAL_TYPE")) : "";
                                    interval_value = !reader_get_execute_main.IsDBNull(reader_get_execute_main.GetOrdinal("INTERVAL_VALUE")) ? reader_get_execute_main.GetInt16(reader_get_execute_main.GetOrdinal("INTERVAL_VALUE")) : 0;
                                    is_running = !reader_get_execute_main.IsDBNull(reader_get_execute_main.GetOrdinal("IS_RUNNING")) ? reader_get_execute_main.GetInt16(reader_get_execute_main.GetOrdinal("IS_RUNNING")) : 0;
                                    last_run = !reader_get_execute_main.IsDBNull(reader_get_execute_main.GetOrdinal("LAST_RUN")) ? reader_get_execute_main.GetDateTime(reader_get_execute_main.GetOrdinal("LAST_RUN")).ToString("yyyy-MM-dd HH:mm:ss") : Convert.ToDateTime("1001-01-01 00:00:00").ToString("yyyy-MM-dd HH:mm:ss");
                                    next_run = !reader_get_execute_main.IsDBNull(reader_get_execute_main.GetOrdinal("NEXT_RUN")) ? reader_get_execute_main.GetDateTime(reader_get_execute_main.GetOrdinal("NEXT_RUN")).ToString("yyyy-MM-dd HH:mm:ss") : Convert.ToDateTime("1001-01-01 00:00:00").ToString("yyyy-MM-dd HH:mm:ss");
                                    created_at = !reader_get_execute_main.IsDBNull(reader_get_execute_main.GetOrdinal("CREATED_AT")) ? reader_get_execute_main.GetDateTime(reader_get_execute_main.GetOrdinal("CREATED_AT")).ToString("yyyy-MM-dd HH:mm:ss") : Convert.ToDateTime("1001-01-01 00:00:00").ToString("yyyy-MM-dd HH:mm:ss");
                                    created_by = !reader_get_execute_main.IsDBNull(reader_get_execute_main.GetOrdinal("CREATED_BY")) ? reader_get_execute_main.GetString(reader_get_execute_main.GetOrdinal("CREATED_BY")) : "";
                                    updated_at = !reader_get_execute_main.IsDBNull(reader_get_execute_main.GetOrdinal("UPDATED_AT")) ? reader_get_execute_main.GetDateTime(reader_get_execute_main.GetOrdinal("UPDATED_AT")).ToString("yyyy-MM-dd HH:mm:ss") : Convert.ToDateTime("1001-01-01 00:00:00").ToString("yyyy-MM-dd HH:mm:ss");
                                    updated_by = !reader_get_execute_main.IsDBNull(reader_get_execute_main.GetOrdinal("UPDATED_BY")) ? reader_get_execute_main.GetString(reader_get_execute_main.GetOrdinal("UPDATED_BY")) : "";
                                }
                            }
                        }
                        cmd_get_execute_main.Parameters.Clear();

                    }
                    con_get_execute_main.Close();
                    con_get_execute_main.Dispose();
                }
            }
            catch (Exception ex)
            {
                error_status++;
                error_msg = ex.ToString();
                Error_log_general(ex.ToString(), "Check_can_execute", "Check_can_execute");
            }
            #endregion

            if (error_status > 0)
            {
                return_status = false;
                return_message = error_msg;
            }
            else
            {
                #region check execute main exists
                if (execute_main_record_count == 0)
                {
                    return_status = false;
                    return_message = "Task Not Found";
                    stop_continue++;
                    System.Diagnostics.Debug.WriteLine(return_message);
                }
                else
                {
                    if (is_active == 1)
                    {
                        if (child_transaction_guid == null || child_transaction_guid == "")
                        {
                            return_status = false;
                            return_message = "Child Task Not Found";
                            stop_continue++;
                            System.Diagnostics.Debug.WriteLine(return_message);
                        }
                        else
                        {
                            if (child_is_active == 0)
                            {
                                return_status = false;
                                return_message = "Child Task Inactive";
                                stop_continue++;
                                System.Diagnostics.Debug.WriteLine(return_message);
                            }
                            else
                            {
                                System.Diagnostics.Debug.WriteLine("Child Task Active");
                            }
                        }
                    }
                    else
                    {
                        return_status = false;
                        return_message = "Task Inactive";
                        stop_continue++;
                        System.Diagnostics.Debug.WriteLine(return_message);
                    }

                    System.Diagnostics.Debug.WriteLine("Task Exist");
                }
                #endregion

                #region check_is_running
                if (stop_continue == 0)
                {
                    if (is_running == 1)
                    {
                        return_status = false;
                        return_message = "Task Is Running";
                        stop_continue++;
                        System.Diagnostics.Debug.WriteLine(return_message);
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("Task Not Running");
                    }
                }
                #endregion

                #region checking start end date
                if (stop_continue == 0)
                {
                    if (is_start_end == 1)
                    {
                        System.Diagnostics.Debug.WriteLine("Check Start End Date");

                        if (Convert.ToDateTime(current_datetime) >= Convert.ToDateTime(start_date))
                        {
                            System.Diagnostics.Debug.WriteLine("Start Date Reach");

                            if (Convert.ToDateTime(current_datetime) <= Convert.ToDateTime(end_date))
                            {
                                System.Diagnostics.Debug.WriteLine("End Date Not Reach");
                            }
                            else
                            {
                                return_status = false;
                                return_message = "End Date Exceed";
                                stop_continue++;
                                System.Diagnostics.Debug.WriteLine(return_message);
                            }
                        }
                        else
                        {
                            return_status = false;
                            return_message = "Start Date Not Reach";
                            stop_continue++;
                            System.Diagnostics.Debug.WriteLine(return_message);
                        }
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("No Check Start End Date");
                    }
                }
                #endregion

                #region checking start end time value
                string start_at_date = DateTime.Now.ToString("yyyy-MM-dd");
                string end_at_date = DateTime.Now.ToString("yyyy-MM-dd");
                if (stop_continue == 0)
                {
                    if (start_at >= end_at)
                    {
                        //start_at_date = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");
                        end_at_date = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");
                        //return_status = false;
                        //return_message = "Error Start and End Time";
                        //stop_continue++;
                        //System.Diagnostics.Debug.WriteLine(return_message);
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("Start and End Time Correct");
                    }
                }
                #endregion

                #region checking start end task time
                if (stop_continue == 0)
                {
                    string current_date_time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    string start_at_date_time = start_at_date + " " + start_at;
                    string end_at_date_time = end_at_date + " " + end_at;

                    bool isWithinRange;

                    if (start_at < end_at)
                    {
                        isWithinRange = current_time >= start_at && current_time <= end_at;
                    }
                    else
                    {
                        // Handle the case where the range spans across two days
                        isWithinRange = current_time >= start_at || current_time <= end_at;
                    }

                    if (isWithinRange)
                    {
                        System.Diagnostics.Debug.WriteLine("Inside Execute Time");
                    }
                    else
                    {
                        return_status = false;
                        return_message = "Outside Execute Time";
                        stop_continue++;
                        System.Diagnostics.Debug.WriteLine(return_message);
                    }

                    //if (Convert.ToDateTime(current_date_time) >= Convert.ToDateTime(start_at_date_time) && Convert.ToDateTime(current_date_time) <= Convert.ToDateTime(end_at_date_time))
                    //{
                    //    System.Diagnostics.Debug.WriteLine("Inside Execute Time");
                    //}
                    //else
                    //{
                    //    return_status = false;
                    //    return_message = "Outside Execute Time";
                    //    stop_continue++;
                    //    System.Diagnostics.Debug.WriteLine(return_message);
                    //}

                    #region backup_code
                    //if (   >= start_at && current_time <= end_at)
                    //{
                    //    System.Diagnostics.Debug.WriteLine("Inside Execute Time");
                    //}
                    //else
                    //{
                    //    return_status = false;
                    //    return_message = "Outside Execute Time";
                    //    stop_continue++;
                    //    System.Diagnostics.Debug.WriteLine(return_message);
                    //}
                    #endregion
                }
                #endregion

                #region check next run time
                if (stop_continue == 0)
                {
                    if (Convert.ToDateTime(current_datetime) >= Convert.ToDateTime(next_run))
                    {
                        System.Diagnostics.Debug.WriteLine("Reach Next Run TIme");
                    }
                    else
                    {
                        return_status = false;
                        return_message = "Not Reach Execute Time";
                        stop_continue++;
                        System.Diagnostics.Debug.WriteLine(return_message);
                    }
                }
                #endregion
            }

            response.return_status = return_status;
            response.return_message = return_message;
            response.interval_type = interval_type;
            response.interval_value = interval_value;

            String data = JsonConvert.SerializeObject(response);
            JObject jdata = JObject.Parse(data);

            return jdata;
        }

        public JObject Check_child_code_can_execute(string code)
        {
            Check_can_execute_child_jobject_content response = new Check_can_execute_child_jobject_content();

            string mysqlconnectstring = Mysqlconnectstring();
            string database = GBLDB;

            string child_task_guid = "";
            string task_code = code;
            string file_path = "";
            string file_name = "";
            string file_extension = "";
            System.Diagnostics.Debug.WriteLine(task_code);

            #region variable
            Boolean can_execute = false;
            #endregion

            #region check_execute_child_code
            using (var con_check_execute_child_code = new MySqlConnection(mysqlconnectstring + "UseAffectedRows=True;convert zero datetime=True;"))
            {
                con_check_execute_child_code.Open();

                string check_execute_child_code = "SELECT a.* FROM " + database + ".EXECUTE_TASK_CHILD a WHERE a.EXECUTE_CHILD_CODE = @execute_child_code AND a.IS_ACTIVE = 1 LIMIT 1;";
                System.Diagnostics.Debug.WriteLine(check_execute_child_code);
                using (var cmd_check_execute_child_code = new MySqlCommand(check_execute_child_code, con_check_execute_child_code))
                {
                    //transaction_check_execute_child_code = con_check_execute_child_code.BeginTransaction();

                    cmd_check_execute_child_code.Parameters.AddWithValue("@execute_child_code", task_code);
                    using (var reader_check_execute_child_code = cmd_check_execute_child_code.ExecuteReader())
                    {
                        if (reader_check_execute_child_code.HasRows)
                        {
                            can_execute = true;
                            while (reader_check_execute_child_code.Read())
                            {
                                child_task_guid = !reader_check_execute_child_code.IsDBNull(reader_check_execute_child_code.GetOrdinal("TRANSACTION_GUID")) ? reader_check_execute_child_code.GetString(reader_check_execute_child_code.GetOrdinal("TRANSACTION_GUID")) : "";
                                file_path = !reader_check_execute_child_code.IsDBNull(reader_check_execute_child_code.GetOrdinal("FILE_PATH")) ? reader_check_execute_child_code.GetString(reader_check_execute_child_code.GetOrdinal("FILE_PATH")) : "";
                                file_name = !reader_check_execute_child_code.IsDBNull(reader_check_execute_child_code.GetOrdinal("FILE_NAME")) ? reader_check_execute_child_code.GetString(reader_check_execute_child_code.GetOrdinal("FILE_NAME")) : "";
                                file_extension = !reader_check_execute_child_code.IsDBNull(reader_check_execute_child_code.GetOrdinal("FILE_EXTENSION")) ? reader_check_execute_child_code.GetString(reader_check_execute_child_code.GetOrdinal("FILE_EXTENSION")) : "";
                            }
                        }//close if has rows
                    }//close reader
                    cmd_check_execute_child_code.Parameters.Clear();

                }
                con_check_execute_child_code.Close();
                con_check_execute_child_code.Dispose();
            }
            #endregion

            response.return_status = can_execute;
            response.file_path = file_path;
            response.file_name = file_name;
            response.file_extension = file_extension;
            response.child_task_guid = child_task_guid;

            String data = JsonConvert.SerializeObject(response);
            JObject jdata = JObject.Parse(data);

            return jdata;
        }

        public Boolean Update_next_run(string task, string execute_task_main_code, string interval_type, int interval_value)
        {
            string mysqlconnectstring = Mysqlconnectstring();
            string database = GBLDB;
            Boolean return_status = false;

            try
            {
                using (var con_update_next_run = new MySqlConnection(mysqlconnectstring + "UseAffectedRows=True;"))
                {
                    con_update_next_run.Open();
                    MySqlTransaction transaction_update_next_run;
                    transaction_update_next_run = con_update_next_run.BeginTransaction();
                    string update_next_run = "";

                    if (interval_type == "MINUTE")
                    {
                        update_next_run = "UPDATE " + database + ".EXECUTE_TASK_MAIN a SET a.NEXT_RUN = DATE_ADD(DATE_ADD(CONCAT(CURDATE(),' ',START_AT), INTERVAL (TIMESTAMPDIFF(MINUTE,IF(CONCAT(CURDATE(),' ',START_AT) > NOW(),DATE_ADD(CONCAT(CURDATE(),' ',START_AT),INTERVAL -1 DAY),CONCAT(CURDATE(),' ',START_AT)),NOW()) - (TIMESTAMPDIFF(MINUTE,IF(CONCAT(CURDATE(),' ',START_AT) > NOW(),DATE_ADD(CONCAT(CURDATE(),' ',START_AT),INTERVAL -1 DAY),CONCAT(CURDATE(),' ',START_AT)),NOW()) % IF(INTERVAL_VALUE = 0,1,INTERVAL_VALUE)) + INTERVAL_VALUE) MINUTE), INTERVAL IF(START_AT > END_AT AND NOW() < START_AT,-1,0) DAY),a.IS_RUNNING = @is_running,a.UPDATED_AT = NOW(),a.UPDATED_BY = @updated_by,a.LAST_RUN = NOW() WHERE a.EXECUTE_MAIN_CODE = @execute_main_code;";
                    }
                    else if (interval_type == "HOUR")
                    {
                        update_next_run = "UPDATE " + database + ".EXECUTE_TASK_MAIN a SET a.NEXT_RUN = DATE_ADD(DATE_ADD(CONCAT(CURDATE(),' ',START_AT), INTERVAL (TIMESTAMPDIFF(HOUR,IF(CONCAT(CURDATE(),' ',START_AT) > NOW(),DATE_ADD(CONCAT(CURDATE(),' ',START_AT),INTERVAL -1 DAY),CONCAT(CURDATE(),' ',START_AT)),NOW()) - (TIMESTAMPDIFF(HOUR,IF(CONCAT(CURDATE(),' ',START_AT) > NOW(),DATE_ADD(CONCAT(CURDATE(),' ',START_AT),INTERVAL -1 DAY),CONCAT(CURDATE(),' ',START_AT)),NOW()) % IF(INTERVAL_VALUE = 0,1,INTERVAL_VALUE)) + INTERVAL_VALUE) HOUR), INTERVAL IF(START_AT > END_AT AND NOW() < START_AT,-1,0) DAY),a.IS_RUNNING = @is_running,a.UPDATED_AT = NOW(),a.UPDATED_BY = @updated_by,a.LAST_RUN = NOW() WHERE a.EXECUTE_MAIN_CODE = @execute_main_code;";
                    }
                    else if (interval_type == "DAY")
                    {
                        update_next_run = "UPDATE " + database + ".EXECUTE_TASK_MAIN a SET a.NEXT_RUN = DATE_ADD(DATE_ADD(CONCAT(CURDATE(),' ',START_AT), INTERVAL (TIMESTAMPDIFF(DAY,IF(CONCAT(CURDATE(),' ',START_AT) > NOW(),DATE_ADD(CONCAT(CURDATE(),' ',START_AT),INTERVAL -1 DAY),CONCAT(CURDATE(),' ',START_AT)),NOW()) - (TIMESTAMPDIFF(DAY,IF(CONCAT(CURDATE(),' ',START_AT) > NOW(),DATE_ADD(CONCAT(CURDATE(),' ',START_AT),INTERVAL -1 DAY),CONCAT(CURDATE(),' ',START_AT)),NOW()) % IF(INTERVAL_VALUE = 0,1,INTERVAL_VALUE)) + INTERVAL_VALUE) DAY), INTERVAL IF(START_AT > END_AT AND NOW() < START_AT,-1,0) DAY),a.IS_RUNNING = @is_running,a.UPDATED_AT = NOW(),a.UPDATED_BY = @updated_by,a.LAST_RUN = NOW() WHERE a.EXECUTE_MAIN_CODE = @execute_main_code;";
                    }

                    System.Diagnostics.Debug.WriteLine(update_next_run);
                    using (var cmd_update_next_run = new MySqlCommand(update_next_run, con_update_next_run))
                    {
                        //transaction_update_next_run = con_update_next_run.BeginTransaction();
                        cmd_update_next_run.Transaction = transaction_update_next_run;

                        cmd_update_next_run.Parameters.AddWithValue("@execute_main_code", execute_task_main_code);
                        cmd_update_next_run.Parameters.AddWithValue("@updated_by", "INTERFACE");
                        cmd_update_next_run.Parameters.AddWithValue("@is_running", 0);
                        cmd_update_next_run.Parameters.AddWithValue("@interval_value", interval_value);
                        cmd_update_next_run.ExecuteNonQuery();
                        cmd_update_next_run.Parameters.Clear();
                    }

                    try
                    {
                        transaction_update_next_run.Commit();
                    }
                    catch (Exception ex)
                    {
                        Error_log_general(ex.ToString(), "Update_next_run", "Update_next_run");
                        transaction_update_next_run.Rollback();
                    }

                    con_update_next_run.Close();
                    con_update_next_run.Dispose();
                    return_status = true;
                }
            }
            catch (Exception ex)
            {
                return_status = false;
                string ex_message = ex.ToString();
                System.Diagnostics.Debug.WriteLine(ex_message);
                Error_log_general(ex_message, task, "update_next_run");
            }

            return return_status;
        }

        public Boolean Update_is_running(string task, string execute_task_main_code)
        {
            string mysqlconnectstring = Mysqlconnectstring();
            string database = GBLDB;
            Boolean return_status = false;

            try
            {
                using (var con_update_is_running = new MySqlConnection(mysqlconnectstring + "UseAffectedRows=True;"))
                {
                    con_update_is_running.Open();
                    MySqlTransaction transaction_update_is_running;
                    transaction_update_is_running = con_update_is_running.BeginTransaction();
                    string update_is_running = "";

                    update_is_running = "UPDATE " + database + ".EXECUTE_TASK_MAIN a SET a.IS_RUNNING = @is_running,a.UPDATED_AT = NOW(),a.UPDATED_BY = @updated_by WHERE a.EXECUTE_MAIN_CODE = @execute_main_code;";

                    System.Diagnostics.Debug.WriteLine(update_is_running);
                    using (var cmd_update_is_running = new MySqlCommand(update_is_running, con_update_is_running))
                    {
                        //transaction_update_is_running = con_update_is_running.BeginTransaction();
                        cmd_update_is_running.Transaction = transaction_update_is_running;

                        cmd_update_is_running.Parameters.AddWithValue("@execute_main_code", execute_task_main_code);
                        cmd_update_is_running.Parameters.AddWithValue("@updated_by", "INTERFACE");
                        cmd_update_is_running.Parameters.AddWithValue("@is_running", 1);
                        cmd_update_is_running.ExecuteNonQuery();
                        cmd_update_is_running.Parameters.Clear();
                    }
                    try
                    {
                        transaction_update_is_running.Commit();
                    }
                    catch (Exception ex)
                    {
                        Error_log_general(ex.ToString(), "Update_is_running", "Update_is_running");
                        transaction_update_is_running.Rollback();
                    }

                    con_update_is_running.Close();
                    con_update_is_running.Dispose();
                    return_status = true;
                }
            }
            catch (Exception ex)
            {
                return_status = false;
                string ex_message = ex.ToString();
                System.Diagnostics.Debug.WriteLine(ex_message);
                Error_log_general(ex_message, task, "update_is_running");
            }

            return return_status;
        }

        public Boolean Kiil_query(string module, dynamic kill_id)
        {
            string mysqlconnectstring = Mysqlconnectstring();
            string database = GBLDB;
            Boolean return_status = false;

            try
            {
                using (var con_insert_document2 = new MySqlConnection(mysqlconnectstring + "UseAffectedRows=True;convert zero datetime=True;"))
                {
                    con_insert_document2.Open();
                    var commandText = "KILL " + kill_id + ";";
                    using (var killCommand = new MySqlCommand(commandText, con_insert_document2))
                    {
                        killCommand.ExecuteNonQuery();
                    }
                    con_insert_document2.Close();
                    con_insert_document2.Dispose();
                    return_status = true;
                }
            }
            catch (Exception ex)
            {
                Error_log_general(ex.ToString(), "Kill_QUERY", module);
            }

            return return_status;
        }

        public string get_task_url(string wareid, string module_type, string task)
        {
            string shoot_send_tp_url = "";
            string mysqlconnectstring = Mysqlconnectstring();
            string database = GBLDB;
            string database_intact = GBLDB2;

            #region get_send_request_url
            using (var con_get_url_task = new MySqlConnection(mysqlconnectstring + "UseAffectedRows=True;convert zero datetime=True;"))
            {
                con_get_url_task.Open();

                string get_url_task = "SELECT a.* FROM  " + database + ".API_LINK a WHERE a.module_type = @module_type AND a.task = @task AND a.is_active = @is_active;";
                System.Diagnostics.Debug.WriteLine(get_url_task);
                using (var cmd_get_url_task = new MySqlCommand(get_url_task, con_get_url_task))
                {
                    cmd_get_url_task.Parameters.AddWithValue("@module_type", module_type);
                    cmd_get_url_task.Parameters.AddWithValue("@task", task);
                    cmd_get_url_task.Parameters.AddWithValue("@is_active", 1);
                    using (var reader_get_url_task = cmd_get_url_task.ExecuteReader())
                    {
                        if (reader_get_url_task.HasRows)
                        {
                            while (reader_get_url_task.Read())
                            {
                                shoot_send_tp_url = !reader_get_url_task.IsDBNull(reader_get_url_task.GetOrdinal("task_link")) ? reader_get_url_task.GetString(reader_get_url_task.GetOrdinal("task_link")) : "";
                            }
                        }
                    }
                    cmd_get_url_task.Parameters.Clear();

                }

                con_get_url_task.Close();
            }
            #endregion

            return shoot_send_tp_url;
        }

        public Boolean Insert_send_log_main(string main_table, string module, string log_uuid_string, string system_code, string comlogdb)
        {
            string mysqlconnectstring = Mysqlconnectstring();
            //string database = GBLDB;
            string database_log = comlogdb;

            int is_error = 0;

            #region INSERT LOG
            try
            {
                using (var con_insert_document = new MySqlConnection(mysqlconnectstring))
                {
                    con_insert_document.Open();
                    MySqlTransaction transaction_insert_document;
                    transaction_insert_document = con_insert_document.BeginTransaction();
                    string insert_document_query = "";
                    try
                    {

                        #region insert log
                        string log_status = "";

                        insert_document_query = "INSERT INTO " + database_log + "." + main_table + " (TRANSACTION_GUID, MODULE, STATUS, RETURN_MESSAGE, CREATED_AT, CREATED_BY)" +
                        " VALUES(@TRANSACTION_GUID, @MODULE, @STATUS, @RETURN_MESSAGE, NOW(), @CREATED_BY);";
                        using (var cmd_insert_document = new MySqlCommand(insert_document_query, con_insert_document))
                        {
                            //cmd_insert_document.CommandTimeout = GBLTIMEOUT;
                            cmd_insert_document.Transaction = transaction_insert_document;

                            cmd_insert_document.Parameters.AddWithValue("@MODULE", module);
                            cmd_insert_document.Parameters.AddWithValue("@TRANSACTION_GUID", log_uuid_string);
                            cmd_insert_document.Parameters.AddWithValue("@STATUS", log_status);
                            cmd_insert_document.Parameters.AddWithValue("@RETURN_MESSAGE", "");
                            cmd_insert_document.Parameters.AddWithValue("@CREATED_BY", system_code);

                            cmd_insert_document.ExecuteNonQuery();
                            cmd_insert_document.Parameters.Clear();
                        }
                        #endregion

                        transaction_insert_document.Commit();
                    }
                    catch (Exception ex)
                    {
                        Error_log_general(ex.ToString(), "Insert_notification_send_log_main", "Insert_log_" + module);
                        is_error++;
                        transaction_insert_document.Rollback();
                    }

                    con_insert_document.Close();
                    con_insert_document.Dispose();
                }
            }
            catch (Exception ex)
            {
                Error_log_general(ex.ToString(), "Insert_notification_send_log_main", "Insert_log_" + module);
                is_error++;
            }
            #endregion

            if (is_error > 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public Boolean Insert_send_log_child(string main_table, string child_table, string module, string log_uuid_string, string system_code, Boolean status, string error_msg, JObject receive_json, JObject return_json, string comlogdb)
        {
            string mysqlconnectstring = Mysqlconnectstring();
            //string database = GBLDB;
            //string database_log = GBLLOGDB;
            string database_log = comlogdb;

            int is_error = 0;
            int is_log = 0;

            #region insert log
            using (var con_insert_document = new MySqlConnection(mysqlconnectstring))
            {
                con_insert_document.Open();
                MySqlTransaction transaction_insert_document;
                transaction_insert_document = con_insert_document.BeginTransaction();
                string insert_document_query = "";

                try
                {
                    #region insert log
                    string log_status = status.ToString();

                    insert_document_query = "INSERT INTO " + database_log + "." + child_table + " (TRANSACTION_GUID, MAIN_TRANSACTION_GUID, MODULE, RECEIVE_JSON, RETURN_JSON, CREATED_AT, CREATED_BY)" +
                    " VALUES(REPLACE(UPPER(UUID()),'-',''), @MAIN_TRANSACTION_GUID, @MODULE, @RECEIVE_JSON, @RETURN_JSON, NOW(), @CREATED_BY);";
                    using (var cmd_insert_document = new MySqlCommand(insert_document_query, con_insert_document))
                    {
                        //cmd_insert_document.CommandTimeout = GBLTIMEOUT;
                        cmd_insert_document.Transaction = transaction_insert_document;

                        cmd_insert_document.Parameters.AddWithValue("@MODULE", module);
                        cmd_insert_document.Parameters.AddWithValue("@MAIN_TRANSACTION_GUID", log_uuid_string);
                        cmd_insert_document.Parameters.AddWithValue("@RECEIVE_JSON", receive_json);
                        cmd_insert_document.Parameters.AddWithValue("@RETURN_JSON", return_json);
                        cmd_insert_document.Parameters.AddWithValue("@CREATED_BY", system_code);

                        cmd_insert_document.ExecuteNonQuery();
                        cmd_insert_document.Parameters.Clear();
                    }
                    #endregion

                    #region Update log
                    insert_document_query = "UPDATE " + database_log + "." + main_table + " a SET a.STATUS = @STATUS, RETURN_MESSAGE = @ERROR_MSG WHERE a.TRANSACTION_GUID = @GUID;";
                    using (var cmd_insert_document = new MySqlCommand(insert_document_query, con_insert_document))
                    {
                        //cmd_insert_document.CommandTimeout = GBLTIMEOUT;
                        cmd_insert_document.Transaction = transaction_insert_document;

                        cmd_insert_document.Parameters.AddWithValue("@GUID", log_uuid_string);
                        cmd_insert_document.Parameters.AddWithValue("@STATUS", log_status);
                        cmd_insert_document.Parameters.AddWithValue("@ERROR_MSG", error_msg);

                        cmd_insert_document.ExecuteNonQuery();
                        cmd_insert_document.Parameters.Clear();
                    }
                    #endregion

                    transaction_insert_document.Commit();
                }
                catch (Exception ex)
                {
                    Error_log_general(ex.ToString(), "Insert_notification_send_log_child", "Insert_log_" + module);
                    is_error++;
                    transaction_insert_document.Rollback();
                }
                con_insert_document.Close();
                con_insert_document.Dispose();
            }
            #endregion

            if (is_error > 0)
            {
                return false;
            }
            else
            {
                return true;
            }

        }



        #region WINDOW FRAMEWORK
        public Form1()
        {
            InitializeComponent();
            timer_current.Start();
            this.Hide();
            this.ShowInTaskbar = false;
            this.notifyIcon1.Visible = true;
            this.WindowState = FormWindowState.Minimized;

            expire_status_sync.WorkerReportsProgress = true;
            expire_status_sync.WorkerSupportsCancellation = true;

            send_emal_7days_sync.WorkerReportsProgress = true;
            send_emal_7days_sync.WorkerSupportsCancellation = true;

            send_emal_1days_sync.WorkerReportsProgress = true;
            send_emal_1days_sync.WorkerSupportsCancellation = true;

            payment_status_sync.WorkerReportsProgress = true;
            payment_status_sync.WorkerSupportsCancellation = true;
        }

        private void timer_current_Tick(object sender, EventArgs e)
        {
            DateTime dtcurrent = DateTime.Now;
            this.timer_current_text.Text = dtcurrent.ToString("yyyy-MM-dd hh:mm:ss tt");
        }

        private void notifyIcon1_BalloonTipClicked(object sender, EventArgs e)
        {
            this.Show();
            this.notifyIcon1.Visible = true;
            this.ShowInTaskbar = true;
            this.WindowState = FormWindowState.Normal;
        }

        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            this.Show();
            this.notifyIcon1.Visible = true;
            this.ShowInTaskbar = true;
            this.WindowState = FormWindowState.Normal;
        }

        private void FormIN_Load(object sender, EventArgs e)
        {
            ReadInitialVariable();

            this.notifyIcon1.Text = exe_title;
            this.Text = exe_title;
            this.Icon = new Icon(sAppPath + "\\IntactLogo2_transparent_128.ico");
            //this.Icon = new Icon(sAppPath + "\\repeat.ico");
            //this.ControlBox = false;

            Process current_process = Process.GetCurrentProcess();
            string programe_name = current_process.ProcessName;
            //Process[] processes = Process.GetProcessesByName(programe_task);
            //MessageBox.Show(programe_name);
            Process[] processes = Process.GetProcessesByName(programe_name);
            //Console.WriteLine(processes.Length);
            if (processes.Length > 1)
            {
                MessageBox.Show("Programe Running");
                Application_close();
            }

            if (readSucc)
            {
                expire_status_sync.RunWorkerAsync();
                send_emal_7days_sync.RunWorkerAsync();
                send_emal_1days_sync.RunWorkerAsync();
                payment_status_sync.RunWorkerAsync();
            }
        }

        private void FormIN_Move(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Minimized)
            {
                this.Hide();
                this.notifyIcon1.Visible = true;
                this.notifyIcon1.ShowBalloonTip(x, message, message2, ToolTipIcon.Info);
                this.Icon = new Icon(sAppPath + "\\IntactLogo2_transparent_128.ico");
            }
            else if (FormWindowState.Normal == this.WindowState)
            {
                this.notifyIcon1.Visible = true;
                this.ShowInTaskbar = true;
                this.Icon = new Icon(sAppPath + "\\IntactLogo2_transparent_128.ico");
            }
        }

        private void FormIN_FormClosing(object sender, FormClosingEventArgs e)
        {
            sync_expire_status_button.Enabled = false;
            send_email_7days_button.Enabled = false;
            send_email_1days_button.Enabled = false;
            sync_payment_status_button.Enabled = false;

            manualStop1 = true;
            manualStop2 = true;
            manualStop3 = true;
            manualStop4 = true;

            if (expire_status_sync.IsBusy || send_emal_7days_sync.IsBusy || send_emal_1days_sync.IsBusy || payment_status_sync.IsBusy)
            {
                expire_status_sync.CancelAsync();
                sync_expire_status_textbox.AppendText("Cancellation in Progress\r\n");
                sync_expire_status_textbox.AppendText("...........................................\r\n");

                send_emal_7days_sync.CancelAsync();
                send_email_7days_textbox.AppendText("Cancellation in Progress\r\n");
                send_email_7days_textbox.AppendText("...........................................\r\n");

                send_emal_1days_sync.CancelAsync();
                send_email_1days_textbox.AppendText("Cancellation in Progress\r\n");
                send_email_1days_textbox.AppendText("...........................................\r\n");

                payment_status_sync.CancelAsync();
                sync_payment_status_textbox.AppendText("Cancellation in Progress\r\n");
                sync_payment_status_textbox.AppendText("...........................................\r\n");

                e.Cancel = true;
            }
            else
            {
                e.Cancel = false;
                Application_close();
            }
        }


        #region BUTTON 
        private void sync_expire_status_button_Click(object sender, EventArgs e)
        {
            sync_expire_status_button_Clicked = true;
        }

        private void send_email_7days_button_Click(object sender, EventArgs e)
        {
            send_email_7days_button_Clicked = true;
        }

        private void send_email_1days_button_Click(object sender, EventArgs e)
        {
            send_email_1days_button_Clicked = true;
        }

        private void sync_paymeny_status_button_Click(object sender, EventArgs e)
        {
            sync_payment_status_button_Clicked = true;
        }
        #endregion


        #region [BG1] SYNC_EXPIRE_STATUS
        private void expire_status_sync_DoWork(object sender, DoWorkEventArgs e)
        {
            if (SYNC_EXPIRE_STATUS_TAB != "Y")
            {
                expire_status_sync.ReportProgress(1, "Task Disabled");
                return;
            }

            BackgroundWorker worker1 = sender as BackgroundWorker;
            manualStop1 = false;

            string progress_message = "";
            bool shoot_status = false;

            string exexute_task_main_code = "EXPIRE_STATUS_SYNC";
            string exexute_task_child_code = "EXPIRE_STATUS_SYNC";
            string sync_main_table = "LOG_SYNC_DOCUMENT_MAIN";
            string sync_child_table = "LOG_SYNC_DOCUMENT_CHILD";

            #region LOOPING
            do
            {
                while (!manualStop1)
                {
                    sync_expire_status_button_Clicked = false;

                    JObject check_execute_reponse = Check_can_execute(exexute_task_main_code);
                    bool check_return_status = Convert.ToBoolean(check_execute_reponse["return_status"]);
                    string check_return_message = check_execute_reponse["return_message"].ToString();

                    if (check_return_status)
                    {
                        string interval_type = check_execute_reponse["interval_type"].ToString();
                        int interval_value = Convert.ToInt32(check_execute_reponse["interval_value"]);
                        JObject check_execute_child_reponse_jobject = Check_child_code_can_execute(exexute_task_child_code);
                        Boolean check_execute_child_reponse = Convert.ToBoolean(check_execute_child_reponse_jobject["return_status"]);

                        if (check_execute_child_reponse)
                        {
                            if (IS_RUNNING_FLAG == "Y")
                            {
                                Boolean update_is_runnning_status = Update_is_running("EXPIRE_STATUS_SYNC", exexute_task_main_code);
                            }

                            string file_path = check_execute_child_reponse_jobject["file_path"].ToString();
                            string file_name = check_execute_child_reponse_jobject["file_name"].ToString();
                            string file_extension = check_execute_child_reponse_jobject["file_extension"].ToString();
                            string child_task_guid = check_execute_child_reponse_jobject["child_task_guid"].ToString();

                            string mysql_now = Get_mysql_now();
                            string file_name_time = mysql_now.Replace("-", "").Replace(":", "").Replace(" ", "");

                            string mysqlconnectstring = Mysqlconnectstring();
                            string database = GBLDB;

                            shoot_status = true;

                            #region SHOOT_API_LINK [Execute_expire_status_subscribe]
                            if (shoot_status == true)
                            {
                                string generate_url = get_task_url("", "subscribe", "Execute_expire_status_subscribe");
                                Boolean generate_api_response = false;
                                string generate_api_response_message = "";
                                JObject generate_api_response_result = new JObject();

                                if (!string.IsNullOrEmpty(generate_url))
                                {
                                    #region PREPARE VARIABLE
                                    var obj = new
                                    {
                                        execute_user = "AUTO_SYNC",
                                    };
                                    string send_json_string = JsonConvert.SerializeObject(obj);
                                    JObject send_json = JObject.Parse(send_json_string);
                                    #endregion

                                    Uri generate_u = new Uri(generate_url);
                                    var generate_payload = JsonConvert.SerializeObject(send_json);
                                    HttpContent generate_c = new StringContent(generate_payload, Encoding.UTF8, "application/json");
                                    var generate_t = Task.Run(() => PostURI(generate_u, generate_c));
                                    generate_t.Wait();
                                    JObject generate_j = JObject.Parse(generate_t.Result);

                                    #region RESPONSE
                                    try
                                    {
                                        shoot_status = true;
                                        generate_api_response = Convert.ToBoolean(generate_j["status"]);
                                        generate_api_response_message = generate_j["message"].ToString();
                                    }
                                    catch (Exception ex)
                                    {
                                        shoot_status = false;
                                        generate_api_response = false;
                                        generate_api_response_message = ex.ToString();
                                    }
                                    #endregion
                                }
                                else
                                {
                                    shoot_status = false;
                                    generate_api_response = false;
                                    generate_api_response_message = "Link empty";
                                }

                                progress_message = generate_api_response ? " Return Message Successfully (" + generate_api_response_message + ")" : " Return Message Unsuccessfully (" + generate_api_response_message + ")";
                                expire_status_sync.ReportProgress(generate_api_response ? 100 : 50, progress_message);
                            }
                            #endregion

                            #region UPDATE_NEXT_RUNTIME
                            if (interval_type == "MINUTE" || interval_type == "HOUR" || interval_type == "DAY")
                            {
                                Update_next_run("EXPIRE_STATUS_SYNC", exexute_task_main_code, interval_type, interval_value);
                            }
                            #endregion
                        }
                        else
                        {
                            progress_message = " Executed Unsuccessfully (Child Code Inactive)";
                            expire_status_sync.ReportProgress(50, progress_message);
                        }
                    }
                    else
                    {
                        progress_message = " Executed Unsuccessfully (" + check_return_message + ")";
                        expire_status_sync.ReportProgress(50, progress_message);
                    }

                    if (expire_status_sync.CancellationPending) { e.Cancel = true; break; }

                    #region EXECUTE INTERNAL TIMER LOOPING
                    DateTime executeTime = DateTime.Now.AddSeconds(SYNC_EXPIRE_STATUS_EXEINTERVAL);
                    while (DateTime.Now <= executeTime && !sync_expire_status_button_Clicked)
                    {
                        if (expire_status_sync.CancellationPending) { e.Cancel = true; break; }
                        System.Threading.Thread.Sleep(1000);
                    }
                    #endregion
                }

                if (expire_status_sync.CancellationPending) { e.Cancel = true; break; }

                #region RETRY TIME TIMER LOOPING
                DateTime retryTime = DateTime.Now.AddSeconds(GBLRETRYTIME);
                while (DateTime.Compare(DateTime.Now, retryTime) <= 0)
                {
                    if (expire_status_sync.CancellationPending) { e.Cancel = true; break; }
                    System.Threading.Thread.Sleep(1000);
                }
                #endregion

            } while (!manualStop1);
            #endregion
        }

        private void expire_status_sync_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            if (!expire_status_sync.CancellationPending)
            {
                this.notifyIcon1.Icon = new Icon(sAppPath + "\\okay.ico");

                if (e.ProgressPercentage == 0) // ERROR
                {
                    String errmsg = (String)e.UserState;
                    this.sync_expire_status_textbox.Text = "Error: " + errmsg + "\r\n";
                    this.sync_expire_status_textbox.BackColor = Color.Red;
                    this.notifyIcon1.Icon = new Icon(sAppPath + "\\alert.ico");
                }

                if (e.ProgressPercentage == 1) // CLOSE [DISABLE TAB]
                {
                    String errmsg = (String)e.UserState;
                    this.sync_expire_status_textbox.Text = "Message: " + errmsg + "\r\n";
                    this.sync_expire_status_textbox.BackColor = Color.Red;
                    this.notifyIcon1.Icon = new Icon(sAppPath + "\\alert.ico");
                }

                if (e.ProgressPercentage == 50) // RETURN FAIL
                {
                    String text_message = (String)e.UserState;
                    String dnow = DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss tt");
                    this.sync_expire_status_textbox.BackColor = Color.White;
                    this.sync_expire_status_textbox.AppendText("\r\nLast Update: " + dnow + "\r\n\r\nFail to Execute : " + text_message + "\r\n\r\n");
                }

                if (e.ProgressPercentage == 100) // RETURN SUCCESS
                {
                    String text_message = (String)e.UserState;
                    String dnow = DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss tt");
                    this.sync_expire_status_textbox.BackColor = Color.White;
                    this.sync_expire_status_textbox.AppendText("\r\nLast Update: " + dnow + "\r\n\r\nSuccess to Execute : " + text_message + "\r\n\r\n");
                }
            }
        }
        private void expire_status_sync_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Cancelled)
            {
                manualStop1 = true;
                this.sync_expire_status_textbox.BackColor = Color.Empty;
                this.sync_expire_status_textbox.AppendText("Sync Process Stopped\r\n");
                this.sync_expire_status_textbox.AppendText("...........................................\r\n");

                if (!(expire_status_sync.IsBusy || send_emal_7days_sync.IsBusy || send_emal_1days_sync.IsBusy))
                {
                    Application_close();
                }
                else
                {
                    this.sync_expire_status_textbox.AppendText("Wait for another process stop\r\n");
                    this.sync_expire_status_textbox.AppendText("...........................................\r\n");
                }
            }
            else if (e.Error != null)
            {
                sync_expire_status_textbox.AppendText(e.Error.Message + "\r\n");
                sync_expire_status_textbox.AppendText("...........................................\r\n");
            }
            //else
            //{
            //    received_document_textbox.AppendText("Sync Process Completed\r\n");
            //    received_document_textbox.AppendText("...........................................\r\n");
            //}
        }
        #endregion

        #region [BG2] SEND_EMAIL_7DAYS
        private void send_email_7days_sync_DoWork(object sender, DoWorkEventArgs e)
        {
            if (SEND_EMAIL_7DAYS_TAB != "Y")
            {
                send_emal_7days_sync.ReportProgress(1, "Task Disabled");
                return;
            }

            BackgroundWorker worker2 = sender as BackgroundWorker;
            manualStop2 = false;

            string progress_message = "";
            bool shoot_status = false;

            string exexute_task_main_code = "SEND_EMAIL_7DAYS_SYNC";
            string exexute_task_child_code = "SEND_EMAIL_7DAYS_SYNC";
            string sync_main_table = "LOG_SYNC_DOCUMENT_MAIN";
            string sync_child_table = "LOG_SYNC_DOCUMENT_CHILD";

            #region LOOPING
            do
            {
                while (!manualStop2)
                {
                    send_email_7days_button_Clicked = false;

                    JObject check_execute_reponse = Check_can_execute(exexute_task_main_code);
                    bool check_return_status = Convert.ToBoolean(check_execute_reponse["return_status"]);
                    string check_return_message = check_execute_reponse["return_message"].ToString();

                    if (check_return_status)
                    {
                        string interval_type = check_execute_reponse["interval_type"].ToString();
                        int interval_value = Convert.ToInt32(check_execute_reponse["interval_value"]);
                        JObject check_execute_child_reponse_jobject = Check_child_code_can_execute(exexute_task_child_code);
                        Boolean check_execute_child_reponse = Convert.ToBoolean(check_execute_child_reponse_jobject["return_status"]);

                        if (check_execute_child_reponse)
                        {
                            if (IS_RUNNING_FLAG == "Y")
                            {
                                Boolean update_is_runnning_status = Update_is_running("SEND_EMAIL_7DAYS_SYNC", exexute_task_main_code);
                            }

                            string file_path = check_execute_child_reponse_jobject["file_path"].ToString();
                            string file_name = check_execute_child_reponse_jobject["file_name"].ToString();
                            string file_extension = check_execute_child_reponse_jobject["file_extension"].ToString();
                            string child_task_guid = check_execute_child_reponse_jobject["child_task_guid"].ToString();

                            string mysql_now = Get_mysql_now();
                            string file_name_time = mysql_now.Replace("-", "").Replace(":", "").Replace(" ", "");

                            string mysqlconnectstring = Mysqlconnectstring();
                            string database = GBLDB;

                            shoot_status = true;

                            #region SHOOT_API_LINK [Execute_send_email_request_payment]
                            if (shoot_status == true)
                            {
                                string generate_url = get_task_url("", "subscribe", "Execute_send_email_request_payment");
                                Boolean generate_api_response = false;
                                string generate_api_response_message = "";
                                JObject generate_api_response_result = new JObject();

                                if (!string.IsNullOrEmpty(generate_url))
                                {
                                    #region PREPARE VARIABLE
                                    var obj = new
                                    {
                                        execute_user = "AUTO_SYNC",
                                        duration = 7,
                                        duration_type = "DAY",
                                    };
                                    string send_json_string = JsonConvert.SerializeObject(obj);
                                    JObject send_json = JObject.Parse(send_json_string);
                                    #endregion

                                    Uri generate_u = new Uri(generate_url);
                                    var generate_payload = JsonConvert.SerializeObject(send_json);
                                    HttpContent generate_c = new StringContent(generate_payload, Encoding.UTF8, "application/json");
                                    var generate_t = Task.Run(() => PostURI(generate_u, generate_c));
                                    generate_t.Wait();
                                    JObject generate_j = JObject.Parse(generate_t.Result);

                                    #region RESPONSE
                                    try
                                    {
                                        shoot_status = true;
                                        generate_api_response = Convert.ToBoolean(generate_j["status"]);
                                        generate_api_response_message = generate_j["message"].ToString();
                                    }
                                    catch (Exception ex)
                                    {
                                        shoot_status = false;
                                        generate_api_response = false;
                                        generate_api_response_message = ex.ToString();
                                    }
                                    #endregion
                                }
                                else
                                {
                                    shoot_status = false;
                                    generate_api_response = false;
                                    generate_api_response_message = "Link empty";
                                }

                                progress_message = generate_api_response ? " Return Message Successfully (" + generate_api_response_message + ")" : " Return Message Unsuccessfully (" + generate_api_response_message + ")";
                                send_emal_7days_sync.ReportProgress(generate_api_response ? 100 : 50, progress_message);
                            }
                            #endregion

                            #region UPDATE_NEXT_RUNTIME
                            if (interval_type == "MINUTE" || interval_type == "HOUR" || interval_type == "DAY")
                            {
                                Update_next_run("SEND_EMAIL_7DAYS_SYNC", exexute_task_main_code, interval_type, interval_value);
                            }
                            #endregion

                        }
                        else
                        {
                            progress_message = " Executed Unsuccessfully (Child Code Inactive)";
                            send_emal_7days_sync.ReportProgress(50, progress_message);
                        }
                    }
                    else
                    {
                        progress_message = " Executed Unsuccessfully (" + check_return_message + ")";
                        send_emal_7days_sync.ReportProgress(50, progress_message);
                    }

                    if (send_emal_7days_sync.CancellationPending) { e.Cancel = true; break; }

                    #region EXECUTE INTERNAL TIMER LOOPING
                    DateTime executeTime = DateTime.Now.AddSeconds(SEND_EMAIL_7DAYS_EXEINTERVAL);
                    while (DateTime.Now <= executeTime && !send_email_7days_button_Clicked)
                    {
                        if (send_emal_7days_sync.CancellationPending) { e.Cancel = true; break; }
                        System.Threading.Thread.Sleep(1000);
                    }
                    #endregion
                }

                if (send_emal_7days_sync.CancellationPending) { e.Cancel = true; break; }

                #region RETRY TIME TIMER LOOPING
                DateTime retryTime = DateTime.Now.AddSeconds(GBLRETRYTIME);
                while (DateTime.Compare(DateTime.Now, retryTime) <= 0)
                {
                    if (send_emal_7days_sync.CancellationPending) { e.Cancel = true; break; }
                    System.Threading.Thread.Sleep(1000);
                }
                #endregion

            } while (!manualStop2);
            #endregion
        }

        private void send_email_7days_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            if (!send_emal_7days_sync.CancellationPending)
            {
                this.notifyIcon1.Icon = new Icon(sAppPath + "\\okay.ico");

                if (e.ProgressPercentage == 0) // ERROR
                {
                    String errmsg = (String)e.UserState;
                    this.send_email_7days_textbox.Text = "Error: " + errmsg + "\r\n";
                    this.send_email_7days_textbox.BackColor = Color.Red;
                    this.notifyIcon1.Icon = new Icon(sAppPath + "\\alert.ico");
                }

                if (e.ProgressPercentage == 1) // CLOSE [DISABLE TAB]
                {
                    String errmsg = (String)e.UserState;
                    this.send_email_7days_textbox.Text = "Message: " + errmsg + "\r\n";
                    this.send_email_7days_textbox.BackColor = Color.Red;
                    this.notifyIcon1.Icon = new Icon(sAppPath + "\\alert.ico");
                }

                if (e.ProgressPercentage == 50) // RETURN FAIL
                {
                    String text_message = (String)e.UserState;
                    String dnow = DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss tt");
                    this.send_email_7days_textbox.BackColor = Color.White;
                    this.send_email_7days_textbox.AppendText("\r\nLast Update: " + dnow + "\r\n\r\nFail to Execute : " + text_message + "\r\n\r\n");
                }

                if (e.ProgressPercentage == 100) // RETURN SUCCESS
                {
                    String text_message = (String)e.UserState;
                    String dnow = DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss tt");
                    this.send_email_7days_textbox.BackColor = Color.White;
                    this.send_email_7days_textbox.AppendText("\r\nLast Update: " + dnow + "\r\n\r\nSuccess to Execute : " + text_message + "\r\n\r\n");
                }
            }
        }

        private void send_email_7days_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Cancelled)
            {
                manualStop1 = true;
                this.send_email_7days_textbox.BackColor = Color.Empty;
                this.send_email_7days_textbox.AppendText("Sync Process Stopped\r\n");
                this.send_email_7days_textbox.AppendText("...........................................\r\n");

                if (!(expire_status_sync.IsBusy || send_emal_7days_sync.IsBusy || send_emal_1days_sync.IsBusy))
                {
                    Application_close();
                }
                else
                {
                    this.send_email_7days_textbox.AppendText("Wait for another process stop\r\n");
                    this.send_email_7days_textbox.AppendText("...........................................\r\n");
                }
            }
            else if (e.Error != null)
            {
                send_email_7days_textbox.AppendText(e.Error.Message + "\r\n");
                send_email_7days_textbox.AppendText("...........................................\r\n");
            }
        }
        #endregion

        #region [BG3] SEND_EMAIL_1DAYS
        private void send_email_1days_sync_DoWork(object sender, DoWorkEventArgs e)
        {
            if (SEND_EMAIL_1DAYS_TAB != "Y")
            {
                send_emal_1days_sync.ReportProgress(1, "Task Disabled");
                return;
            }

            BackgroundWorker worker3 = sender as BackgroundWorker;
            manualStop3 = false;

            string progress_message = "";
            bool shoot_status = false;

            string exexute_task_main_code = "SEND_EMAIL_1DAYS_SYNC";
            string exexute_task_child_code = "SEND_EMAIL_1DAYS_SYNC";
            string sync_main_table = "LOG_SYNC_DOCUMENT_MAIN";
            string sync_child_table = "LOG_SYNC_DOCUMENT_CHILD";

            #region LOOPING
            do
            {
                while (!manualStop1)
                {
                    send_email_1days_button_Clicked = false;

                    JObject check_execute_reponse = Check_can_execute(exexute_task_main_code);
                    bool check_return_status = Convert.ToBoolean(check_execute_reponse["return_status"]);
                    string check_return_message = check_execute_reponse["return_message"].ToString();

                    if (check_return_status)
                    {
                        string interval_type = check_execute_reponse["interval_type"].ToString();
                        int interval_value = Convert.ToInt32(check_execute_reponse["interval_value"]);
                        JObject check_execute_child_reponse_jobject = Check_child_code_can_execute(exexute_task_child_code);
                        Boolean check_execute_child_reponse = Convert.ToBoolean(check_execute_child_reponse_jobject["return_status"]);

                        if (check_execute_child_reponse)
                        {
                            if (IS_RUNNING_FLAG == "Y")
                            {
                                Boolean update_is_runnning_status = Update_is_running("SEND_EMAIL_1DAYS_SYNC", exexute_task_main_code);
                            }

                            string file_path = check_execute_child_reponse_jobject["file_path"].ToString();
                            string file_name = check_execute_child_reponse_jobject["file_name"].ToString();
                            string file_extension = check_execute_child_reponse_jobject["file_extension"].ToString();
                            string child_task_guid = check_execute_child_reponse_jobject["child_task_guid"].ToString();

                            string mysql_now = Get_mysql_now();
                            string file_name_time = mysql_now.Replace("-", "").Replace(":", "").Replace(" ", "");

                            string mysqlconnectstring = Mysqlconnectstring();
                            string database = GBLDB;

                            shoot_status = true;

                            #region SHOOT_API_LINK [Execute_send_email_request_payment]
                            if (shoot_status == true)
                            {
                                string generate_url = get_task_url("", "subscribe", "Execute_send_email_request_payment");
                                Boolean generate_api_response = false;
                                string generate_api_response_message = "";
                                JObject generate_api_response_result = new JObject();

                                if (!string.IsNullOrEmpty(generate_url))
                                {
                                    #region PREPARE VARIABLE
                                    var obj = new
                                    {
                                        execute_user = "AUTO_SYNC",
                                        duration = 1,
                                        duration_type = "DAY",
                                    };
                                    string send_json_string = JsonConvert.SerializeObject(obj);
                                    JObject send_json = JObject.Parse(send_json_string);
                                    #endregion

                                    Uri generate_u = new Uri(generate_url);
                                    var generate_payload = JsonConvert.SerializeObject(send_json);
                                    HttpContent generate_c = new StringContent(generate_payload, Encoding.UTF8, "application/json");
                                    var generate_t = Task.Run(() => PostURI(generate_u, generate_c));
                                    generate_t.Wait();
                                    JObject generate_j = JObject.Parse(generate_t.Result);

                                    #region RESPONSE
                                    try
                                    {
                                        shoot_status = true;
                                        generate_api_response = Convert.ToBoolean(generate_j["status"]);
                                        generate_api_response_message = generate_j["message"].ToString();
                                    }
                                    catch (Exception ex)
                                    {
                                        shoot_status = false;
                                        generate_api_response = false;
                                        generate_api_response_message = ex.ToString();
                                    }
                                    #endregion
                                }
                                else
                                {
                                    shoot_status = false;
                                    generate_api_response = false;
                                    generate_api_response_message = "Link empty";
                                }

                                progress_message = generate_api_response ? " Return Message Successfully (" + generate_api_response_message + ")" : " Return Message Unsuccessfully (" + generate_api_response_message + ")";
                                send_emal_1days_sync.ReportProgress(generate_api_response ? 100 : 50, progress_message);
                            }
                            #endregion

                            #region UPDATE_NEXT_RUNTIME
                            if (interval_type == "MINUTE" || interval_type == "HOUR" || interval_type == "DAY")
                            {
                                Update_next_run("SEND_EMAIL_1DAYS_SYNC", exexute_task_main_code, interval_type, interval_value);
                            }
                            #endregion


                        }
                        else
                        {
                            progress_message = " Executed Unsuccessfully (Child Code Inactive)";
                            send_emal_1days_sync.ReportProgress(50, progress_message);
                        }
                    }
                    else
                    {
                        progress_message = " Executed Unsuccessfully (" + check_return_message + ")";
                        send_emal_1days_sync.ReportProgress(50, progress_message);
                    }

                    if (send_emal_1days_sync.CancellationPending) { e.Cancel = true; break; }

                    #region EXECUTE INTERNAL TIMER LOOPING
                    DateTime executeTime = DateTime.Now.AddSeconds(SEND_EMAIL_1DAYS_EXEINTERVAL);
                    while (DateTime.Now <= executeTime && !send_email_1days_button_Clicked)
                    {
                        if (send_emal_1days_sync.CancellationPending) { e.Cancel = true; break; }
                        System.Threading.Thread.Sleep(1000);
                    }
                    #endregion
                }

                if (send_emal_1days_sync.CancellationPending) { e.Cancel = true; break; }

                #region RETRY TIME TIMER LOOPING
                DateTime retryTime = DateTime.Now.AddSeconds(GBLRETRYTIME);
                while (DateTime.Compare(DateTime.Now, retryTime) <= 0)
                {
                    if (send_emal_1days_sync.CancellationPending) { e.Cancel = true; break; }
                    System.Threading.Thread.Sleep(1000);
                }
                #endregion

            } while (!manualStop3);
            #endregion
        }

        private void send_email_1days_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            if (!send_emal_1days_sync.CancellationPending)
            {
                this.notifyIcon1.Icon = new Icon(sAppPath + "\\okay.ico");

                if (e.ProgressPercentage == 0) // ERROR
                {
                    String errmsg = (String)e.UserState;
                    this.send_email_1days_textbox.Text = "Error: " + errmsg + "\r\n";
                    this.send_email_1days_textbox.BackColor = Color.Red;
                    this.notifyIcon1.Icon = new Icon(sAppPath + "\\alert.ico");
                }

                if (e.ProgressPercentage == 1) // CLOSE [DISABLE TAB]
                {
                    String errmsg = (String)e.UserState;
                    this.send_email_1days_textbox.Text = "Message: " + errmsg + "\r\n";
                    this.send_email_1days_textbox.BackColor = Color.Red;
                    this.notifyIcon1.Icon = new Icon(sAppPath + "\\alert.ico");
                }

                if (e.ProgressPercentage == 50) // RETURN FAIL
                {
                    String text_message = (String)e.UserState;
                    String dnow = DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss tt");
                    this.send_email_1days_textbox.BackColor = Color.White;
                    this.send_email_1days_textbox.AppendText("\r\nLast Update: " + dnow + "\r\n\r\nFail to Execute : " + text_message + "\r\n\r\n");
                }

                if (e.ProgressPercentage == 100) // RETURN SUCCESS
                {
                    String text_message = (String)e.UserState;
                    String dnow = DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss tt");
                    this.send_email_1days_textbox.BackColor = Color.White;
                    this.send_email_1days_textbox.AppendText("\r\nLast Update: " + dnow + "\r\n\r\nSuccess to Execute : " + text_message + "\r\n\r\n");
                }
            }
        }

        private void send_email_1days_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Cancelled)
            {
                manualStop3 = true;
                this.send_email_1days_textbox.BackColor = Color.Empty;
                this.send_email_1days_textbox.AppendText("Sync Process Stopped\r\n");
                this.send_email_1days_textbox.AppendText("...........................................\r\n");

                if (!(expire_status_sync.IsBusy || send_emal_7days_sync.IsBusy || send_emal_1days_sync.IsBusy))
                {
                    Application_close();
                }
                else
                {
                    this.send_email_1days_textbox.AppendText("Wait for another process stop\r\n");
                    this.send_email_1days_textbox.AppendText("...........................................\r\n");
                }
            }
            else if (e.Error != null)
            {
                send_email_1days_textbox.AppendText(e.Error.Message + "\r\n");
                send_email_1days_textbox.AppendText("...........................................\r\n");
            }
            
        }
        #endregion

        #region [BG4] SYNC_PAYMENT_STATUS
        private void payment_status_sync_DoWork(object sender, DoWorkEventArgs e)
        {
            if (SYNC_PAYMENT_STATUS_TAB != "Y")
            {
                payment_status_sync.ReportProgress(1, "Task Disabled");
                return;
            }

            BackgroundWorker worker4 = sender as BackgroundWorker;
            manualStop4 = false;

            string progress_message = "";
            bool shoot_status = false;

            string exexute_task_main_code = "PAYMENT_STATUS_SYNC";
            string exexute_task_child_code = "PAYMENT_STATUS_SYNC";
            string sync_main_table = "LOG_SYNC_DOCUMENT_MAIN";
            string sync_child_table = "LOG_SYNC_DOCUMENT_CHILD";

            #region LOOPING
            do
            {
                while (!manualStop1)
                {
                    sync_payment_status_button_Clicked = false;

                    JObject check_execute_reponse = Check_can_execute(exexute_task_main_code);
                    bool check_return_status = Convert.ToBoolean(check_execute_reponse["return_status"]);
                    string check_return_message = check_execute_reponse["return_message"].ToString();

                    if (check_return_status)
                    {
                        string interval_type = check_execute_reponse["interval_type"].ToString();
                        int interval_value = Convert.ToInt32(check_execute_reponse["interval_value"]);
                        JObject check_execute_child_reponse_jobject = Check_child_code_can_execute(exexute_task_child_code);
                        Boolean check_execute_child_reponse = Convert.ToBoolean(check_execute_child_reponse_jobject["return_status"]);

                        if (check_execute_child_reponse)
                        {
                            if (IS_RUNNING_FLAG == "Y")
                            {
                                Boolean update_is_runnning_status = Update_is_running("PAYMENT_STATUS_SYNC", exexute_task_main_code);
                            }

                            string file_path = check_execute_child_reponse_jobject["file_path"].ToString();
                            string file_name = check_execute_child_reponse_jobject["file_name"].ToString();
                            string file_extension = check_execute_child_reponse_jobject["file_extension"].ToString();
                            string child_task_guid = check_execute_child_reponse_jobject["child_task_guid"].ToString();

                            string mysql_now = Get_mysql_now();
                            string file_name_time = mysql_now.Replace("-", "").Replace(":", "").Replace(" ", "");

                            string mysqlconnectstring = Mysqlconnectstring();
                            string database = GBLDB;

                            shoot_status = true;

                            #region SHOOT_API_LINK [Execute_payment_status]
                            if (shoot_status == true)
                            {
                                string generate_url = get_task_url("", "subscribe", "Execute_payment_status");
                                Boolean generate_api_response = false;
                                string generate_api_response_message = "";
                                JObject generate_api_response_result = new JObject();

                                if (!string.IsNullOrEmpty(generate_url))
                                {
                                    #region PREPARE VARIABLE
                                    var obj = new
                                    {
                                        execute_user = "AUTO_SYNC",
                                    };
                                    string send_json_string = JsonConvert.SerializeObject(obj);
                                    JObject send_json = JObject.Parse(send_json_string);
                                    #endregion

                                    Uri generate_u = new Uri(generate_url);
                                    var generate_payload = JsonConvert.SerializeObject(send_json);
                                    HttpContent generate_c = new StringContent(generate_payload, Encoding.UTF8, "application/json");
                                    var generate_t = Task.Run(() => PostURI(generate_u, generate_c));
                                    generate_t.Wait();
                                    JObject generate_j = JObject.Parse(generate_t.Result);

                                    #region RESPONSE
                                    try
                                    {
                                        shoot_status = true;
                                        generate_api_response = Convert.ToBoolean(generate_j["status"]);
                                        generate_api_response_message = generate_j["message"].ToString();
                                    }
                                    catch (Exception ex)
                                    {
                                        shoot_status = false;
                                        generate_api_response = false;
                                        generate_api_response_message = ex.ToString();
                                    }
                                    #endregion
                                }
                                else
                                {
                                    shoot_status = false;
                                    generate_api_response = false;
                                    generate_api_response_message = "Link empty";
                                }

                                progress_message = generate_api_response ? " Return Message Successfully (" + generate_api_response_message + ")" : " Return Message Unsuccessfully (" + generate_api_response_message + ")";
                                payment_status_sync.ReportProgress(generate_api_response ? 100 : 50, progress_message);
                            }
                            #endregion

                            #region UPDATE_NEXT_RUNTIME
                            if (interval_type == "MINUTE" || interval_type == "HOUR" || interval_type == "DAY")
                            {
                                Update_next_run("PAYMENT_STATUS_SYNC", exexute_task_main_code, interval_type, interval_value);
                            }
                            #endregion
                        }
                        else
                        {
                            progress_message = " Executed Unsuccessfully (Child Code Inactive)";
                            payment_status_sync.ReportProgress(50, progress_message);
                        }
                    }
                    else
                    {
                        progress_message = " Executed Unsuccessfully (" + check_return_message + ")";
                        payment_status_sync.ReportProgress(50, progress_message);
                    }

                    if (payment_status_sync.CancellationPending) { e.Cancel = true; break; }

                    #region EXECUTE INTERNAL TIMER LOOPING
                    DateTime executeTime = DateTime.Now.AddSeconds(SYNC_PAYMENT_STATUS_EXEINTERVAL);
                    while (DateTime.Now <= executeTime && !sync_payment_status_button_Clicked)
                    {
                        if (payment_status_sync.CancellationPending) { e.Cancel = true; break; }
                        System.Threading.Thread.Sleep(1000);
                    }
                    #endregion
                }

                if (payment_status_sync.CancellationPending) { e.Cancel = true; break; }

                #region RETRY TIME TIMER LOOPING
                DateTime retryTime = DateTime.Now.AddSeconds(GBLRETRYTIME);
                while (DateTime.Compare(DateTime.Now, retryTime) <= 0)
                {
                    if (payment_status_sync.CancellationPending) { e.Cancel = true; break; }
                    System.Threading.Thread.Sleep(1000);
                }
                #endregion

            } while (!manualStop4);
            #endregion
        }

        private void payment_status_sync_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            if (!payment_status_sync.CancellationPending)
            {
                this.notifyIcon1.Icon = new Icon(sAppPath + "\\okay.ico");

                if (e.ProgressPercentage == 0) // ERROR
                {
                    String errmsg = (String)e.UserState;
                    this.sync_payment_status_textbox.Text = "Error: " + errmsg + "\r\n";
                    this.sync_payment_status_textbox.BackColor = Color.Red;
                    this.notifyIcon1.Icon = new Icon(sAppPath + "\\alert.ico");
                }

                if (e.ProgressPercentage == 1) // CLOSE [DISABLE TAB]
                {
                    String errmsg = (String)e.UserState;
                    this.sync_payment_status_textbox.Text = "Message: " + errmsg + "\r\n";
                    this.sync_payment_status_textbox.BackColor = Color.Red;
                    this.notifyIcon1.Icon = new Icon(sAppPath + "\\alert.ico");
                }

                if (e.ProgressPercentage == 50) // RETURN FAIL
                {
                    String text_message = (String)e.UserState;
                    String dnow = DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss tt");
                    this.sync_payment_status_textbox.BackColor = Color.White;
                    this.sync_payment_status_textbox.AppendText("\r\nLast Update: " + dnow + "\r\n\r\nFail to Execute : " + text_message + "\r\n\r\n");
                }

                if (e.ProgressPercentage == 100) // RETURN SUCCESS
                {
                    String text_message = (String)e.UserState;
                    String dnow = DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss tt");
                    this.sync_payment_status_textbox.BackColor = Color.White;
                    this.sync_payment_status_textbox.AppendText("\r\nLast Update: " + dnow + "\r\n\r\nSuccess to Execute : " + text_message + "\r\n\r\n");
                }
            }
        }
        private void payment_status_sync_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Cancelled)
            {
                manualStop4 = true;
                this.sync_payment_status_textbox.BackColor = Color.Empty;
                this.sync_payment_status_textbox.AppendText("Sync Process Stopped\r\n");
                this.sync_payment_status_textbox.AppendText("...........................................\r\n");

                if (!(expire_status_sync.IsBusy || send_emal_7days_sync.IsBusy || send_emal_1days_sync.IsBusy || payment_status_sync.IsBusy))
                {
                    Application_close();
                }
                else
                {
                    this.sync_payment_status_textbox.AppendText("Wait for another process stop\r\n");
                    this.sync_payment_status_textbox.AppendText("...........................................\r\n");
                }
            }
            else if (e.Error != null)
            {
                sync_payment_status_textbox.AppendText(e.Error.Message + "\r\n");
                sync_payment_status_textbox.AppendText("...........................................\r\n");
            }
            //else
            //{
            //    received_document_textbox.AppendText("Sync Process Completed\r\n");
            //    received_document_textbox.AppendText("...........................................\r\n");
            //}
        }
        #endregion


        #endregion


    }
}
