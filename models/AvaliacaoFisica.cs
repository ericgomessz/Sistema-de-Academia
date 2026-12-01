using SistemaAcademia.Exceptions;

namespace SistemaAcademia.Models;

public class AvaliacaoFisica
{
    // [PILAR 2: ENCAPSULAMENTO]
    private decimal _pesoKg;
    private decimal _alturaMetros;
    private decimal _cinturaCm;
    private decimal _bracoCm;

    public DateTime Data { get; }
    public string NomeInstrutor { get; }

    public decimal PesoKg
    {
        get { return _pesoKg; }
        private set
        {
            if (value <= 0 || value > 400)
                throw new AcademiaException("O peso deve estar entre 0,1 kg e 400 kg.");
            _pesoKg = value;
        }
    }

    public decimal AlturaMetros
    {
        get { return _alturaMetros; }
        private set
        {
            if (value < 0.50m || value > 2.60m)
                throw new AcademiaException("A altura deve estar entre 0,50 m e 2,60 m.");
            _alturaMetros = value;
        }
    }

    public decimal CinturaCm
    {
        get { return _cinturaCm; }
        private set
        {
            if (value <= 0)
                throw new AcademiaException("A medida da cintura deve ser maior que zero.");
            _cinturaCm = value;
        }
    }

    public decimal BracoCm
    {
        get { return _bracoCm; }
        private set
        {
            if (value <= 0)
                throw new AcademiaException("A medida do braço deve ser maior que zero.");
            _bracoCm = value;
        }
    }

    public AvaliacaoFisica(DateTime data, decimal pesoKg, decimal alturaMetros, decimal cinturaCm, decimal bracoCm, string nomeInstrutor)
    {
        if (string.IsNullOrWhiteSpace(nomeInstrutor))
            throw new AcademiaException("O instrutor responsável pela avaliação é obrigatório.");

        Data = data;
        PesoKg = pesoKg;
        AlturaMetros = alturaMetros;
        CinturaCm = cinturaCm;
        BracoCm = bracoCm;
        NomeInstrutor = nomeInstrutor.Trim();
    }

    public decimal CalcularImc()
    {
        return Math.Round(PesoKg / (AlturaMetros * AlturaMetros), 2);
    }

    public string Resumo()
    {
        return $"{Data:dd/MM/yyyy} | Peso: {PesoKg:F1} kg | Altura: {AlturaMetros:F2} m | IMC: {CalcularImc():F2} | Cintura: {CinturaCm:F1} cm | Braço: {BracoCm:F1} cm | Instrutor: {NomeInstrutor}";
    }
}
