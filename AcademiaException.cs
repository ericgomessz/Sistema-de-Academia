namespace SistemaAcademia.Exceptions;

// [PILAR: HERANÇA] Exceção própria do sistema herdando de Exception
public class AcademiaException : Exception
{
    public AcademiaException(string mensagem) : base(mensagem)
    {
    }
}
