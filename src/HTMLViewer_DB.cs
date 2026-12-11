using Google.Protobuf.WellKnownTypes;
using Microsoft.VisualBasic;
using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Web;

namespace DBPROJ2026_V3
{
     public class HTMLViewer_DB
    {
        HttpListener listen;
        MySqlConnection conn;

        String getmsg = string.Empty;

        public List<object> QUERY(string cmd)
        {

            var getcmd = new MySqlCommand(cmd, conn);
            var rdr = getcmd.ExecuteReader();
            List<object> lst = new List<object>();
            while (rdr.Read())
            {
                lst.Add(rdr.GetValue(0));
            }
            rdr.Close();
            return lst;
        }

        public void APPLY(string cmd)
        {

            var set = new MySqlCommand(cmd, conn);
            try
            {
                var rdr = set.ExecuteScalar();
            }
            catch(Exception e)
            {
                Console.WriteLine("The folowing command was invalid:");
                Console.WriteLine(cmd);
                
            }


        }

        struct workData
        {
            public string data;
            public string url;
        };

        public HTMLViewer_DB()
        {
            conn = new MySqlConnection("Server=localhost; database=db_2026; UID=TESTUSER; password=MFD12/03/24!!!");
            conn.Open();
            listen = new HttpListener();
            string ip = "localhost";
            var hosts = Dns.GetHostEntry(Dns.GetHostName());
            
            listen.Prefixes.Add("http://" + ip + ":8080/");
            var files = Directory.GetFiles("Phase 3 HTML");
            foreach (var fil in files)
            {
                try
                {
                    Console.WriteLine(fil);
                    string f = fil.Substring(fil.LastIndexOf("\\") + 1);
                    
                    Console.WriteLine(f);
                    listen.Prefixes.Add("http://" + ip + ":8080/" + f+"/");
                    listen.Prefixes.Add("http://" + ip + ":8080/index.html/" + f + "/");
                    Console.WriteLine("http://" + ip + ":8080/" + f+"/");
                }

                catch(Exception e)
                {
                    Console.WriteLine("failure");
                    ///if for, SOME REASON, the path has a / at the end or empty path. Why would you do this.
                }
            }
            
            listen.Start();


            
        }

        public void listn()
        {
            while (true)
            {
                HttpListenerContext context = listen.GetContext();
                HttpListenerRequest request = context.Request;
                HttpListenerResponse response = context.Response;
                
                
                if(request.RawUrl == null || (request.RawUrl.LastIndexOf("/") == request.RawUrl.Length - 1))
                {
                    string res = "Please go to http://localhost:8080/index.html";
                    byte[] buf = System.Text.Encoding.UTF8.GetBytes(res);
                    System.IO.Stream ou = response.OutputStream;
                    ou.Write(buf, 0, buf.Length);
                    ou.Close();
                    continue;
                }
                if(request.HasEntityBody)
                {
                    int i = 0;
                    string res = string.Empty;
                    while (i != -1)
                    {
                        i = request.InputStream.ReadByte();

                        if(i >= 0)
                        {
                            res += ((char)(i));
                        }
                        
                    }
                    
                    request.InputStream.Close();
                    Thread t = new Thread(doWork);
                    workData dw;
                    dw.data = res;
                    dw.url = request.RawUrl;
                    t.Start(dw);
                   
                    /* to check input 
                     * */
                    byte[] buf = System.Text.Encoding.UTF8.GetBytes(res);
                    System.IO.Stream ou = response.OutputStream;
                    ou.Write(buf, 0, buf.Length);
                    ou.Close();
                    continue;
                    


                }
                
                string fil = "Phase 3 HTML" + request.RawUrl;
                Console.WriteLine(fil);
                int flag = 0;
                while (request.RawUrl.LastIndexOf("/") != request.RawUrl.IndexOf("/"))
                {
                    try
                    {
                        fil = fil.Substring(request.RawUrl.IndexOf("/") + 1);
                    }
                    catch (Exception e) 
                    {
                        string res = "Please go to http://localhost:8080/index.html";
                        byte[] buf = System.Text.Encoding.UTF8.GetBytes(res);
                        System.IO.Stream ou = response.OutputStream;
                        ou.Write(buf, 0, buf.Length);
                        ou.Close();
                        flag = 1;
                        break;
                    }
                }
                if (flag == 1) //if STILL invalid url gets here
                {
                    continue;
                }
                Console.WriteLine(fil);
                if(!File.Exists(fil))
                {
                    string res = "Please go to http://localhost:8080/index.html";
                    byte[] buf = System.Text.Encoding.UTF8.GetBytes(res);
                    System.IO.Stream ou = response.OutputStream;
                    ou.Write(buf, 0, buf.Length);
                    ou.Close();
                    Console.WriteLine("not exist");
                    continue;
                }
                

                string responseString = System.String.Join("", File.ReadAllLines(fil)); 
                byte[] buffer = System.Text.Encoding.UTF8.GetBytes(responseString);
                // Get a response stream and write the response to it.
                response.ContentLength64 = buffer.Length;
                System.IO.Stream output = response.OutputStream;
                output.Write(buffer, 0, buffer.Length);
                output.Close();
                response.Close();
            }

            
            
        }

        public void doWork(object o)
        {
            workData wd = (workData)o;
            string data = wd.data;
            string url = wd.url;

            Dictionary<string, string> map = new Dictionary<string, string>();
            //do args (put args in map)
            while (data.Contains("&"))
            {
                string datum = data.Substring(0, data.IndexOf("&"));
                if (data.Length > data.IndexOf("&")+1)
                {
                    data = data.Substring(data.IndexOf("&")+1);
                }
                else
                {
                    break;
                }
                if(datum.Contains("="))
                {
                    string left = datum.Substring(0, datum.IndexOf("="));
                    string right = "";
                    if(datum.Length > datum.IndexOf("=") + 1)
                    {
                        right = datum.Substring(datum.IndexOf("=")+1);
                    }
                    try
                    {
                        map.Add(left, right);
                    }
                    catch(Exception e)
                    {
                        map.Remove(left);
                        map.Add(left, right);
                    }
                }
                
            }


            //do last arg
            if (!string.Empty.Equals(data) && data.Contains("="))
            {
                string left = data.Substring(0, data.IndexOf("="));
                string right = "";
                if (data.Length > data.IndexOf("=") + 1)
                {
                    right = data.Substring(data.IndexOf("=") + 1);
                }
                try
                {
                    map.Add(left, right);
                }
                catch (Exception e)
                {
                    map.Remove(left);
                    map.Add(left, right);
                }
            }




            Console.WriteLine(url);

            //predicates

            Predicate<char> check_if_char_invalid = (x) => !char.IsLetterOrDigit(x) && !(x == '%') && !(x == '+') && !(x == '.') && !(x == '-') && !(x == ' ') && !(x == '\n');   //if has unallowed special char

            Predicate<string> check_if_val_invalid = (x) => x.Length > 256 || x.ToList().Exists(check_if_char_invalid); //if empty, null, whitespace or has special chars

            Predicate<string> check_if_req_DNE = (x) => !map.ContainsKey(x);

            Predicate<string> check_if_req_E = (x) => map.ContainsKey(x);

            Predicate<char> check_if_charipInvalid = (x) => !char.IsDigit(x) && !(x == '.') && !(x == '\n');

            Predicate<string> check_if_valipinvalid = (x) => x.ToList().Exists(check_if_charipInvalid);

            Dictionary<string, string> htmlToDB = new Dictionary<string, string>();
            htmlToDB.Add("fname", "Fname");
            htmlToDB.Add("mname", "Mname");
            htmlToDB.Add("lname", "Lname");
            htmlToDB.Add("email", "Email");
            htmlToDB.Add("sex", "Sex");
            htmlToDB.Add("age", "Age");
            htmlToDB.Add("os", "OS");
            htmlToDB.Add("ip_addr", "IP_Addr");
            htmlToDB.Add("genre", "Genres");

            //check if invalid input

            if (map.Values.ToList().Exists(check_if_val_invalid)) //check if there is a invalid value. If so, return empty.
            {
                Console.WriteLine("Failed Input: invalid inp\n-----------");
                foreach (var val in map.Values.ToList())
                {
                    Console.WriteLine(val);
                }
                Console.WriteLine("------------");
                return;
            }


            if (url.Equals("/register_result.html")) //if register new user
            {
                //init strings
                string cmd_user = "INSERT INTO user_ VALUES";
                string cmd_pref = "INSERT INTO preferences_ VALUES";
                string cmd_comp = "INSERT INTO computer_ VALUES";


                string[] req_user = { "fname", "mname", "lname", "email", "sex", "dob" };
                string req_prefrences = "genre";
                string[] req_computer = { "ip_addr", "os" };

                List<string> req = new List<string>();
                req.AddRange(req_user);
                req.Add(req_prefrences);
                req.AddRange(req_computer);

                //check missing chars

                if(!req.Exists(check_if_req_E))//if there is a missing arg, return empty
                {
                    Console.WriteLine("Failed Input: missing args");
                    foreach(var l in map.ToList())
                    {
                        Console.WriteLine(l);
                        
                    }
                    return;
                }

                
                //insert!
                string fname = string.Empty;
                string mname = string.Empty;
                string lname = string.Empty;
                string email = string.Empty;
                string sex = string.Empty;
                string dob = string.Empty;

                string genre = string.Empty;

                string ip_addr = string.Empty;
                string os = string.Empty;

                //get values from map
                map.TryGetValue("fname", out fname);
                map.TryGetValue("mname", out mname);
                map.TryGetValue("lname", out lname);
                map.TryGetValue("email", out email);
                map.TryGetValue("sex", out sex);
                map.TryGetValue("dob", out dob);

                map.TryGetValue("genre", out genre);

                map.TryGetValue("ip_addr", out ip_addr);
                map.TryGetValue("os", out os);

                map.TryGetValue("ip_addr", out ip_addr);
                if (ip_addr.ToList().Exists(check_if_charipInvalid))
                {
                    Console.WriteLine("Failed Input: Invalid Ip.");
                    Console.WriteLine(ip_addr);
                    return;
                }


                //automatic date time parse yyyy-mm-dd
                DateTime dt;
                if(!DateTime.TryParseExact(dob,"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out dt))
                {

                    Console.WriteLine("Failed Input: Date time parse failed.");
                    Console.WriteLine(dob);
                    return;
                }

                //get age
                string age = "" + ((DateTime.Now - dt).Days / 365);


                cmd_user += "( '" + fname + "' , '" + mname + "' , '" + lname + "' , '" + email + "' , '" + sex + "' , '" + age + "' );";

                cmd_pref += "( '" + genre + "' , '" + email + "' );";

                cmd_comp += "( '" + os + "' , '" + ip_addr +"' , '" + email + "' );";

                try
                {

                    APPLY(cmd_user);
                    APPLY(cmd_pref);
                    APPLY(cmd_comp);
                }
                catch(Exception e)
                {
                    
                }

            }
            else if(url.Equals("/update_result.html")) //update / delete
            {
                string cmd_user = "UPDATE user_ SET ";
                string cmd_pref = "UPDATE preferences_ SET ";
                string cmd_comp = "UPDATE computer_ SET ";

                string cmd_DELuser = "DELETE FROM user_ WHERE Email = ";
                string cmd_DELpref = "DELETE FROM preferences_ WHERE Prefer_ID = ";
                string cmd_DELcomp = "DELETE FROM computer_ WHERE Computer_ID = ";
                string cmd_DELrelatedA = "DELETE FROM related_to WHERE User_Email = ";
                string cmd_DELrelatedB = "DELETE FROM related_to WHERE Reference_Email = ";


                string req_existUser = "existing_email";
                string[] req_user = { "fname", "mname", "lname",  "sex", "dob" };
                string req_prefrences = "genre";
                string[] req_computer = { "ip_addr", "os" };

                List<string> req = new List<string>();
                req.AddRange(req_user);
                req.Add(req_prefrences);
                req.AddRange(req_computer);
                req.Add(req_existUser);

                

                if (!req.Exists(check_if_req_E) || !map.ContainsKey("existing_email") || !map.ContainsKey("action"))//if there is missing all args, or no existing email to change, return empty
                {
                    Console.WriteLine("Failed Input: missing all args or existing email or action");
                    return;
                }



                //insert!
                string existing_email = string.Empty;
                string fname = string.Empty;
                string mname = string.Empty;
                string lname = string.Empty;
                string email = string.Empty;
                string sex = string.Empty;
                string dob = string.Empty;
                string age = string.Empty;

                string genre = string.Empty;

                string ip_addr = string.Empty;
                string os = string.Empty;

                string action = string.Empty;
                map.TryGetValue("action", out action);

                if (action.Equals("delete")) //if to delete email
                {
                    map.TryGetValue("existing_email", out existing_email);
                    cmd_DELcomp += "'" + existing_email + "';";
                    cmd_DELpref += "'" + existing_email + "';";
                    cmd_DELuser += "'" + existing_email + "';";
                    cmd_DELrelatedA += "'" + existing_email + "';";
                    cmd_DELrelatedB += "'" + existing_email + "';";
                    APPLY(cmd_DELrelatedA);
                    APPLY(cmd_DELrelatedB);
                    APPLY(cmd_DELcomp);
                    APPLY(cmd_DELpref);
                    APPLY(cmd_DELuser);
                    return;
                }

                
                List<string>toAdd = new List<string>(); 
                Action<string,string> act_toAdd = (x,y) => //adds non null or empty values to toAdd
                {
                    map.TryGetValue(x, out y);
                    if (!string.IsNullOrEmpty(y))
                    {
                        toAdd.Add(x);
                    }

                };  //if not null or empty add key to list

                //add new vals
                //act_toAdd.Invoke("existing_email", existing_email);
                act_toAdd.Invoke("fname",  fname);
                act_toAdd.Invoke("mname",  mname);
                act_toAdd.Invoke("lname",  lname);
                //act_toAdd.Invoke("email",  email); remove since email is a PK
                act_toAdd.Invoke("sex",  sex);
                act_toAdd.Invoke("dob",  dob);


                if (toAdd.Count != 0)
                {

                    if (toAdd.IndexOf("dob") >= 0)
                    {
                        //automatic date time parse yyyy-mm-dd
                        DateTime dt;
                        if (!DateTime.TryParseExact(dob, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                        {

                            Console.WriteLine("Failed Input: Date time parse failed.");
                            Console.WriteLine(dob);
                            return;
                        }

                        //set age
                        age = "" + ((DateTime.Now - dt).Days / 365);

                        //set age and remove dob
                        map.Add("age", age);
                        map.Remove("dob");
                        toAdd.Add("age");
                    }

                    Action<string, string> act_writeTo = (str, x) =>
                    {
                        string z;
                        string x2;
                        htmlToDB.TryGetValue(x, out x2);
                        map.TryGetValue(x, out z);
                        cmd_user += " " + x2 + " = " + "'" + z + "',";

                    };

                    foreach (var l in toAdd)
                    {
                        act_writeTo.Invoke(cmd_user, l);
                    }
                    cmd_user = cmd_user.Substring(0, cmd_user.Length - 1);
                    map.TryGetValue("existing_email", out existing_email);
                    cmd_user += " WHERE Email = '" + existing_email + "';";


                    APPLY(cmd_user);
                    toAdd.Clear(); //clear for next apply
                }

                
                

                
                act_toAdd.Invoke("ip_addr", ip_addr);
                act_toAdd.Invoke("os", os);

                if (toAdd.Count > 0)
                {
                    map.TryGetValue("ip_addr", out ip_addr); 
                    if (toAdd.Contains("ip_addr") && ip_addr.ToList().Exists(check_if_charipInvalid))
                    {
                        Console.WriteLine("Failed Input: Invalid Ip.");
                        Console.WriteLine(ip_addr);
                        foreach(var l in ip_addr.ToList())
                        {
                            Console.WriteLine(l);
                        }
                        Console.WriteLine("-----------");
                        return;
                    }
                    Action<string, string> act_writeTocomp = (str, x) =>
                    {
                        string z;
                        string x2;
                        htmlToDB.TryGetValue(x, out x2);
                        map.TryGetValue(x, out z);
                        cmd_comp += " " + x2 + " = " + "'" + z + "',";
                        //Console.WriteLine(cmd_comp);

                    };
                    foreach (var l in toAdd)
                    {
                        act_writeTocomp.Invoke(cmd_pref, l);
                    }
                    cmd_comp = cmd_comp.Substring(0, cmd_comp.Length - 1);
                    map.TryGetValue("existing_email", out existing_email);
                    cmd_comp += " WHERE Computer_ID = '" + existing_email + "';";

                    APPLY(cmd_comp);
                    toAdd.Clear();
                }

                act_toAdd.Invoke("genre", genre);

                if (toAdd.Count > 0)
                {
                    Action<string, string> act_writeTopref = (str, x) =>
                    {
                        string z;
                        string x2;
                        htmlToDB.TryGetValue(x, out x2);
                        map.TryGetValue(x, out z);
                        cmd_pref += " " + x2 + " = " + "'" + z + "',";

                    };
                    foreach (var l in toAdd)
                    {
                        act_writeTopref.Invoke(cmd_pref, l);
                    }
                    cmd_pref = cmd_pref.Substring(0, cmd_pref.Length - 1);
                    map.TryGetValue("existing_email", out existing_email);
                    cmd_pref += " WHERE Prefer_ID = '" + existing_email + "';";

                    APPLY(cmd_pref);
                    toAdd.Clear();
                }


            }
            else if (url.Equals("/relationship_result.html")) //if add relationship
            {
                //init strings
                string cmd_rel = "INSERT INTO related_to VALUES";
                


                string[] req_related = { "refrence_email", "user_email" };
                

                List<string> req = new List<string>();
                req.AddRange(req_related);
                

                //check missing chars

                if (!req.Exists(check_if_req_E))//if there is a missing arg, return empty
                {
                    Console.WriteLine("Failed Input: missing args");
                    foreach (var l in map.ToList())
                    {
                        Console.WriteLine(l);
                    }
                    return;
                }


                //insert!
                string refrence_email = string.Empty;
                string user_email = string.Empty;
                

                //get values from map
                map.TryGetValue("reference_email", out refrence_email);
                map.TryGetValue("user_email", out user_email);
                

                


                

                cmd_rel += "( '" + user_email + "' , '" + refrence_email + "' );";

                

               

                APPLY(cmd_rel);
                    
                

            }
            
            else if (url.Equals("/search_results.html"))
            {
                
                string[] req_related = { "keywords","report" };

                List<string> req = new List<string>();
                req.AddRange(req_related);

                string report = string.Empty;
                string keywords = string.Empty;

                map.TryGetValue("report", out report);
                map.TryGetValue("keywords", out keywords);

                if(report == null || keywords == null)
                {
                    return;
                }


                foreach(var l in map.ToList())
                {
                    Console.WriteLine(l);
                }

                if (report.Equals("list"))
                {
                    string cmd = "SELECT Fname, Mname, Lname, Email, Sex, Age FROM user_";
                    var getcmd = new MySqlCommand(cmd, conn);
                    MySqlDataReader rdr;
                    try
                    {
                        rdr = getcmd.ExecuteReader();
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("Query command failure");
                        return;
                    }
                    string fin = "|Fname| |Mname| |Lname| |Email| |Sex| |Age|\n|-------------------------------------------|\n\n";
                    while (rdr.Read())
                    {
                        string outpu = string.Empty;
                        outpu += " |"+((string)rdr.GetValue(0));
                        outpu += "| |"+((string)rdr.GetValue(1));
                        outpu += "| |"+((string)rdr.GetValue(2));
                        outpu += "| |"+((string)rdr.GetValue(3));
                        outpu += "| |"+((string)rdr.GetValue(4));
                        outpu += "| |"+((int)rdr.GetValue(5));
                        outpu += "|\n\n";
                        if(outpu.Contains(keywords))
                        {
                            fin += outpu;
                        }
                    }
                    rdr.Close();

                    getmsg = fin;
                    //show details
                    HttpListenerContext context = listen.GetContext();
                    HttpListenerRequest request = context.Request;
                    HttpListenerResponse response = context.Response;

                    Console.WriteLine("Trying to send getmsg..");
                    
                    string res = getmsg;
                    byte[] buf = System.Text.Encoding.UTF8.GetBytes(res);
                    System.IO.Stream ou = response.OutputStream;
                    ou.Write(buf, 0, buf.Length);
                    ou.Close();
                    getmsg = string.Empty;
                    
                }

            }





        }

    }

}
