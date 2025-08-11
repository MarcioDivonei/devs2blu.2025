namespace Interfaces
{
    internal class UsuarioSistema : IAutenticavel
   {
        public string Usuario { get; set; }
        public string Senha { get; set; }
      
        private static List<UsuarioSistema> UsuarioSistemas = new List<UsuarioSistema>
        {
            new UsuarioSistema("Marcio", "12345"),
            new UsuarioSistema("Otavio", "54321"),
            new UsuarioSistema("Marco", "54321")
        };
        public UsuarioSistema(string usuario, string senha)
        {
            Usuario = usuario;
            Senha = senha;
        }
        public void Logar()
        {
            Console.WriteLine("Digite o nome de usuário:");
            var usuario = Console.ReadLine();

            Console.WriteLine("Digite sua senha:");
            var senha = Console.ReadLine();

            bool autenticado = false;

            var user = UsuarioSistemas.Find(user => user.Senha == senha && user.Usuario == usuario );
            if (user != null)
            {
                Console.WriteLine($"Logado com sucesso como {user.Usuario}");
            }
            else
            {
                Console.WriteLine("Usuario ou senha invalidos");
            }


            //foreach (var user in UsuarioSistemas)
            //{
            //    if (user.Autenticar(usuario, senha))
            //    {
            //        Console.WriteLine($"Logado com sucesso como {user.Usuario}");
            //        autenticado = true;
            //        break;
            //    }
            //}
            //if (!autenticado)
            //{
            //    Console.WriteLine("Usuário ou senha inválidos.");
            //}
        }
        public void Deslogar()
        {
            Console.WriteLine("Usuário deslogado.");
        }

        public bool Autenticar(string usuario, string senha)
        {
            return Usuario == usuario && Senha == senha;
        }
   }

   
}

    //{
    //    public string Usuario { get; set; }
    //    public string Senha { get; set; }

    //    private List<UsuarioSistema> UsuarioSistemas = new List<UsuarioSistema> 
    //    { 
    //        new UsuarioSistema("Marcio" , "12345"),
    //        new UsuarioSistema("Otavio", "54321"),
    //        new UsuarioSistema("Marco", "54321")
    //    };
    //    public UsuarioSistema(string usuario, string senha)
    //    {
    //        Usuario = usuario;
    //        Senha = senha;
            
    //    }

    //    public void Logar()
    //    {
    //        Console.WriteLine("Digite o nome de usuario");
    //        var usuario = Console.ReadLine();
    //        Console.WriteLine("Digite sua senha");
    //        var senha = Console.ReadLine();

    //        foreach (var user in UsuarioSistemas)
    //        {
    //            if (user.Usuario == usuario && senha == user.Senha)
    //            {
    //                Console.WriteLine($"Logado com sucesso");
    //            }
    //        }
    //    }


    //    public void Deslogar()
    //    {
    //        Console.WriteLine("Usuario deslogado");
    //    }
    //    public bool Autenticar()
    //    {
    //        return true;
    //    }
    //}
