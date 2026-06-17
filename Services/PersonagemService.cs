using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Principal;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using RpgBlazor.Models.Enuns;

namespace RpgBlazor.Services
{
    public class PersonagemService
    {
        private readonly HttpClient _http;



       public PersonagemService (HttpClient http)
       {
          _http = http;

       }
    
          public async Task <List<PersonagemViewModel>> GetAllASync(string token)
        {
         _http.DefaultRequestHeaders.Authorization =
         new AuthenticationHeaderValue ("bearer", token);

         var response = await _http.GetAsync("Personagens/GetAll");
         var responseContent = await response.Content.ReadAsStringAsync();
         List<PersonagemViewModel> lista = new List<PersonagemViewModel>();

         if (response.IsSuccessStatusCode)
            {
                lista = JsonSerializer
                        .Serialize<List<PersonagemViewModel>> (responseContent, JsonSerializerOptions.Web);
                        return lista;
            }

            else
            {
                
                throw new Exception(responseContent);
            }


        }

        public async Task <PersonagemViewModel> InsertaAsync(string,  token, PersonagemViewModel personagem )
        {
            _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("bearer", token);
            var Content = new StringContent(JsonSerializer.Serialize(personagem));
            Content.Headers.ContentType = new MediaTypeHeaderValue("aplication/json");

            var response = await _http.PostAsync("personagens", content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.isSucceessStatusCode)

            {
              personagem.id = Convert.ToInt32(responsecontent);
              return personagem;

            }

            else
            {
                throw new Exception (responseContent);

            }



        }


    }

    
}