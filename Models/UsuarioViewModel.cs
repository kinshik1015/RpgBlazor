using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RpgBlazor.models
{
public class UsuarioViewModel
{

public int Id {set; get;} 
public string UserName {set; get;} = string.Empty;
public string PasswordString {set; get;} = string.Empty;
public byte[]? Foto {get; set;}
public string Perfil {get; set;} = string.Empty;
public string Email {get; set;} = string.Empty;
public string token {get; set;} string Empty;
public DateTime? DataAcesso {get; set;}




}


}