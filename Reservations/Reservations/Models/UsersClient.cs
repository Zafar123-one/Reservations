using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Formatting;
using System.Web;

namespace Reservations.Models
{
    public class UsersClient
    {
        UsersView uv = new UsersView();        
        public List<T> GetEntityList<T>(string url)
        {
            try
            {
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(uv._BaseURL);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                HttpResponseMessage response = client.GetAsync(url).Result;

                if (response.IsSuccessStatusCode)
                    return response.Content.ReadAsAsync<List<T>>().Result;
                return null;
            }
            catch (Exception ex)
            {
                Log.LogWrite("User Client Service : " + ex.Message.ToString(), "Rest Client ", ex);
                return null;
            }
        }
        public T GetEntityById<T>(string url, decimal id)
        {
            try
            {
                
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(uv._BaseURL);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                HttpResponseMessage response = client.GetAsync(url + id).Result;

                if (response.IsSuccessStatusCode)
                    return response.Content.ReadAsAsync<T>().Result;
                return default(T);
            }
            catch
            {
                return default(T);
            }
        }
        public int InsertEntity<T>(string url, T entity)
        {
            try
            {
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(uv._BaseURL);
                client.DefaultRequestHeaders.TryAddWithoutValidation("Content-Type", "application/json; charset=utf-8");
                HttpResponseMessage response = client.PostAsJsonAsync(url, entity).Result;
                if (response.IsSuccessStatusCode)
                {
                    return response.Content.ReadAsAsync<Int32>().Result;
                }
                return 0;
            }
            catch (Exception ex)
            {
                Log.LogWrite("User Client Service : " + ex.Message.ToString(), "Rest Client ", ex);
                return -1;
            }
        }
        public bool DeleteEntity(string url)
        {
            try
            {
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(uv._BaseURL);
                client.DefaultRequestHeaders.TryAddWithoutValidation("Content-Type", "application/json; charset=utf-8");
                HttpResponseMessage response = client.DeleteAsync(url).Result;
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
        public List<T> GetEntityListById <T>(string url, decimal id)
        {
            try
            {

                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(uv._BaseURL);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                HttpResponseMessage response = client.GetAsync(url + id).Result;

                if (response.IsSuccessStatusCode)
                    return response.Content.ReadAsAsync<List<T>>().Result;
                return default (List<T>);
            }
            catch
            {
                return default (List<T>);
            }
        }
        public List<T> GetEntityListByIds<T>(string url)
        {
            try
            {

                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(uv._BaseURL);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                HttpResponseMessage response = client.GetAsync(url).Result;

                if (response.IsSuccessStatusCode)
                    return response.Content.ReadAsAsync<List<T>>().Result;
                return default(List<T>);
            }
            catch
            {
                return default(List<T>);
            }
        }
        public int GetEntityMaxAccount(string url)
        {
            try
            {
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(uv._BaseURL);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                HttpResponseMessage response = client.GetAsync(url).Result;
                if (response.IsSuccessStatusCode)
                {
                    return response.Content.ReadAsAsync<Int32>().Result;
                }
                return 0;
            }
            catch(Exception ex)
            {
                Log.LogWrite("User Client Service : " + ex.Message.ToString(), "Rest Client ", ex);
                return -1;
            }
        }
        public decimal GetEntityRunningBalance(string url)
        {
            try
            {
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(uv._BaseURL);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                HttpResponseMessage response = client.GetAsync(url).Result;
                if (response.IsSuccessStatusCode)
                {
                    return response.Content.ReadAsAsync<decimal>().Result;
                }
                return 0;
            }
            catch (Exception ex)
            {
                Log.LogWrite("User Client Service : " + ex.Message.ToString(), "Rest Client ", ex);
                return -1;
            }
        }
    }
}