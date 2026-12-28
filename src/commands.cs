using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Net;
using System.Threading.Tasks;
using System.Globalization;
using System.Web.Script.Serialization;
using System.Diagnostics;
using System.Windows.Forms;
partial class Bar {
 static CultureInfo en=CultureInfo.InvariantCulture;
 static Match Command(string q){return Regex.Match(q,@"^(yt|reddit|ai|g)\s+(.+)$",RegexOptions.IgnoreCase);}
 static string Destination(string q){
 var m=Command(q);string key=m.Groups[1].Value.ToLowerInvariant();
 string url=key=="yt"?"https://www.youtube.com/results?search_query=":key=="reddit"?"https://www.reddit.com/search/?q=":key=="ai"?"https://chatgpt.com/?q=":"https://www.google.com/search?hl=en&lr=lang_en&q=";
 return url+Uri.EscapeDataString(m.Success?m.Groups[2].Value:q);
 }
 static string MathResult(string q){
 if(q.Length>150||!Regex.IsMatch(q,@"^[0-9.()+*/×÷% \-]+$")||!Regex.IsMatch(q,@"[+*/×÷%\-]"))return null;
 try{
 string exp=Regex.Replace(q.Replace("×","*").Replace("÷","/"),@"(\d+(?:\.\d+)?)\s*%","($1/100.0)");
 if(exp.Contains("%"))return null;
 using(var table=new DataTable()){
 table.Locale=en;
 var v=Convert.ToDecimal(table.Compute(exp,""),en);
 return v.ToString("0.############",en);}
 }catch{return null;}
 }
 static Match Money(string q){return Regex.Match(q.ToUpperInvariant(),@"^(?:(?:₹|INR)\s*(?<amt>\d+(?:\.\d+)?)\s*(?<src>[A-Z]{3})|(?<amt>\d+(?:\.\d+)?)\s*(?<src>[A-Z]{3})\s+(?:TO|IN)\s+(?<dst>[A-Z]{3}))$");}
 static async Task<string> ReadText(string url){
 using(var c=new WebClient()){
 var job=c.DownloadStringTaskAsync(url);
 if(await Task.WhenAny(job,Task.Delay(6000))!=job){c.CancelAsync();throw new TimeoutException();}
 return await job;}
 }
 static Task<System.Collections.Generic.Dictionary<string,decimal>> cache;
 static DateTime until;
 static async Task<System.Collections.Generic.Dictionary<string,decimal>> Rates(){
 var data=new JavaScriptSerializer().Deserialize<RateData>(await ReadText("https://open.er-api.com/v6/latest/USD"));
 return data.rates;
 }
 public class RateData {public System.Collections.Generic.Dictionary<string,decimal> rates{get;set;}}
 static async Task<string> ConvertMoney(Match m){
 if(cache==null||cache.IsFaulted||DateTime.UtcNow>until){until=DateTime.UtcNow.AddHours(1);cache=Rates();}
 var rates=await cache;
 string src=m.Groups["src"].Value,dst=m.Groups["dst"].Success?m.Groups["dst"].Value:"INR";
 if(!rates.ContainsKey(src)||!rates.ContainsKey(dst))return "Unknown currency";
 decimal amount=decimal.Parse(m.Groups["amt"].Value,en);
 return dst+" "+(amount*rates[dst]/rates[src]).ToString("#,##0.00####",en);
 }
 bool special;
 void Result(string text){
 ClearList();special=true;list.Items.Add(text);LayoutBar();
 }
 async void RunQuery(string q,bool submit){
 q=q.Trim();ClearList();int id=version;if(q.Length==0)return;
 try{
 var m=Command(q);
 if(m.Success){
 if(submit)OpenUrl(Destination(q));
 else Result("Enter  ·  "+(m.Groups[1].Value.ToLowerInvariant()=="ai"?"Ask ChatGPT":new Uri(Destination(q)).Host.Replace("www.","")));
 return;}
 if(q.Equals("ip",StringComparison.OrdinalIgnoreCase)){
 if(!submit){Result("Enter  ·  Show public IP");return;}
 string ip=(await ReadText("https://api.ipify.org")).Trim();
 if(id==version)Result(IPAddress.Parse(ip).ToString());return;}
 string answer=MathResult(q);
 if(answer!=null){Result("= "+answer);return;}
 var money=Money(q);
 if(money.Success){
 var value=await ConvertMoney(money);
 if(id==version)Result(value);return;}
 if(submit){OpenUrl(Destination(q));return;}
 if(!live||q.Length>=200||Regex.IsMatch(q,@"^(?:a|ai|y|yt|r|re|red|redd|reddi|reddit|i|g|₹.*|[0-9.()+*/×÷% \-]+|\d+(?:\.\d+)?\s*[a-z]{0,3}(?:\s+(?:t|to|i|in)\s*[a-z]{0,3})?)$",RegexOptions.IgnoreCase))return;
 var items=await Fetch(q);if(id!=version||!input.Focused)return;
 foreach(var item in items){list.Items.Add(item);if(list.Items.Count==6)break;}LayoutBar();
 }catch{if(id==version&&(submit||Money(q).Success))Result("Unavailable · Try again");}
 }
 void OpenUrl(string url){Process.Start(new ProcessStartInfo(url){UseShellExecute=true});input.Clear();}
 void Choose(int i){
 if(special||i<0)RunQuery(input.Text,true);
 else {string q=list.Items[i].ToString();ClearList();try{OpenUrl(Destination("g "+q));}catch{Result("Browser unavailable");}}
 }
 static void Check(){
 foreach(string s in new[]{"weather hyderabad","yt lofi music","ai explain quantum physics","reddit best pc games","g ai test"})Console.WriteLine(Destination(s));
 foreach(string s in new[]{"25*48","1250 × 18%","2+3*4","(5-2)/2"})Console.WriteLine(MathResult(s));
 foreach(string s in new[]{"₹ 500 USD","100 USD to INR","50 EUR in GBP"})Console.WriteLine(ConvertMoney(Money(s)).GetAwaiter().GetResult());
 Console.WriteLine("IP valid "+(IPAddress.Parse(ReadText("https://api.ipify.org").GetAwaiter().GetResult().Trim())!=null));
 }
}
