using System;
namespace Cadastro
{
    internal class User
    {
        public string NameUser;
        public string Password;
        public string Name;
        public string CPF;

        public override string ToString()
        {
            return "Usuário criado!"
                + Environment.NewLine
                + Environment.NewLine
                + "Nome: " + Name
                + Environment.NewLine
                + "CPF:" + CPF
                + Environment.NewLine
                + "Nome de Usuário: " + NameUser;
        }

    }
}
