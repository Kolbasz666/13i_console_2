using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace _13i_console_2;

internal class ServerConnection
{
    HttpClient client = new HttpClient();
    string baseUrl = "";
    public ServerConnection(string url)
    {
        //http://
        if (!url.StartsWith("http://")) throw new ArgumentException("Hibás url, http:// megadása kötelező");
        baseUrl = url;
    }
    public async void Something()
    {
        List<Subject> subjects = await GetSubjects();
    }
    public async Task<List<Subject>> GetSubjects()
    {
        List<Subject> result = new List<Subject>();
        //const request = new XMLHttpRequest()
        //request.open('get','/subject')
        string url = baseUrl + "/subject";
        try
        {
            HttpResponseMessage response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();
            result = JsonSerializer.Deserialize<List<Subject>>(await response.Content.ReadAsStringAsync());
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
        return result;
    }
    public async Task<Message> DeleteSubjects(int id)
    {
        Message message = new Message();
        string url = baseUrl + "/subject/" + id;
        try
        {
            HttpResponseMessage response = await client.DeleteAsync(url);
            response.EnsureSuccessStatusCode();
            message = JsonSerializer.Deserialize<Message>(await response.Content.ReadAsStringAsync());
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
        return message;
    }

    public async Task<Message> PostUser(string username, string password)
    {
        Message message = new Message();
        string url = baseUrl + "/user";
        try
        {
            string jsonString = JsonSerializer.Serialize(new
            {
                username = username,
                password = password
            });
            HttpContent content = new StringContent(jsonString,Encoding.UTF8, "Application/JSON");
            HttpResponseMessage response = await client.PostAsync(url,content);
            response.EnsureSuccessStatusCode();
            message = JsonSerializer.Deserialize<Message>(await response.Content.ReadAsStringAsync());
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }

        return message;
    }
}
