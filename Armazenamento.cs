using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

// Guarda os dados financeiros que serão salvos no arquivo.
public class DadosFinanceiros
{
    public List<Lancamento> Lancamentos { get; set; } = new List<Lancamento>();
    public Reserva Reserva { get; set; } = new Reserva();
}

public class Armazenamento
{
    // Local onde o arquivo de dados será salvo.
    private static string caminhoArquivo =
        Path.Combine(AppContext.BaseDirectory, "dados.json");

    // Salva os lançamentos e a reserva.
    public static void SalvarDados(List<Lancamento> lancamentos, Reserva reserva)
    {
        DadosFinanceiros dados = new DadosFinanceiros
        {
            Lancamentos = lancamentos,
            Reserva = reserva
        };

        string json = JsonSerializer.Serialize(
            dados,
            new JsonSerializerOptions { WriteIndented = true }
        );

        File.WriteAllText(caminhoArquivo, json);
    }

    // Carrega os dados salvos quando o programa é iniciado.
    public static DadosFinanceiros CarregarDados()
    {
        if (!File.Exists(caminhoArquivo))
            return new DadosFinanceiros();

        string json = File.ReadAllText(caminhoArquivo);

        DadosFinanceiros? dados =
            JsonSerializer.Deserialize<DadosFinanceiros>(json);

        return dados ?? new DadosFinanceiros();
    }
}