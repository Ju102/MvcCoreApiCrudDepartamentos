using MvcCoreApiCrudDepartamentos.Models;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace MvcCoreApiCrudDepartamentos.Services
{
    public class ServiceDepartamentos
    {
        private string ApiUrl;
        private MediaTypeWithQualityHeaderValue header;
        public ServiceDepartamentos(IConfiguration config)
        {
            this.ApiUrl = config.GetValue<string>("ApiUrls:ApiDepartamentos");
            this.header = new MediaTypeWithQualityHeaderValue("application/json");
        }

        private async Task<T> CallApiAsync<T>(string request)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(this.ApiUrl);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(this.header);

                HttpResponseMessage response = await client.GetAsync(request);
                if (response.IsSuccessStatusCode)
                {
                    T data = await response.Content.ReadAsAsync<T>();
                    return data;
                }
                else
                {
                    return default(T);
                }
            }
        }

        public async Task<List<Departamento>> GetDepartamentosAsync()
        {
            string request = "api/departamentos";
            List<Departamento> departamentos = await this.CallApiAsync<List<Departamento>>(request);
            return departamentos;
        }

        public async Task<Departamento> FindDepartamentoAsync(int idDepartamento)
        {
            string request = "api/departamentos/" + idDepartamento;
            Departamento dept = await this.CallApiAsync<Departamento>(request);
            return dept;
        }

        // Los métodos de acción(POST, PUT y DELETE), también pueden ser genéricos
        // Si son peticiones por url, no suelen ser genéricos.
        public async Task CreateDepartamentoAsync(int id, string nombre, string localidad)
        {
            using (HttpClient client = new HttpClient())
            {
                string request = "api/departamentos";
                client.BaseAddress = new Uri(this.ApiUrl);
                client.DefaultRequestHeaders.Clear();
                // client.DefaultRequestHeaders.Accept.Add(this.header); Este solo es necesario si recibo algo(con un GET)

                Departamento dept = new Departamento()
                {
                    IdDepartamento = id,
                    Nombre = nombre,
                    Localidad = localidad
                };

                string json = JsonConvert.SerializeObject(dept);
                // Para enviar información, se utiliza la clase StringContext, que indica la info., el formato y el tipo de información.
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
                HttpResponseMessage response = await client.PostAsync(request, content);

            }
        }

        public async Task UpdateDepartamentoAsync(int id, string nombre, string localidad)
        {
            using (HttpClient client = new HttpClient())
            {
                string request = "api/departamentos";
                client.BaseAddress = new Uri(this.ApiUrl);
                client.DefaultRequestHeaders.Clear();
                // client.DefaultRequestHeaders.Accept.Add(this.header); Este solo es necesario si recibo algo(con un GET)

                Departamento dept = new Departamento()
                {
                    IdDepartamento = id,
                    Nombre = nombre,
                    Localidad = localidad
                };

                string json = JsonConvert.SerializeObject(dept);
                // Para enviar información, se utiliza la clase StringContext, que indica la info., el formato y el tipo de información.
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
                HttpResponseMessage response = await client.PutAsync(request, content);

            }
        }

        public async Task DeleteDepartamentoAsync(int id)
        {
            using (HttpClient client = new HttpClient())
            {
                string request = "api/departamentos/" + id;
                client.BaseAddress = new Uri(this.ApiUrl);
                client.DefaultRequestHeaders.Clear();

                HttpResponseMessage response = await client.DeleteAsync(request);
            }
        }
    }
}
