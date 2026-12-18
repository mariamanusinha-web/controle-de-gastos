using System;
using System.Collections.Generic;
using System.Globalization;

class Program
{
    static void Main()
    {
        // Cria uma carteira para guardar as movimentações.
        Carteira carteira = new Carteira();

        // Guarda a opção escolhida.
        int opção = -1;

        // Mantém o menu funcionando até a opção 0 ser escolhida.
        while (opção != 0)
        {
            Console.Clear();

            Console.WriteLine("=============================");
            Console.WriteLine("||                         ||");
            Console.WriteLine("||   CONTROLE DE GASTOS    ||");
            Console.WriteLine("||                         ||");
            Console.WriteLine("||  Organize seu dinheiro, ||");
            Console.WriteLine("||  cuide do seu futuro!   ||");
            Console.WriteLine("||                         ||");
            Console.WriteLine("=============================");

            Console.WriteLine("==============================");
            Console.WriteLine("[1] Cadastrar movimentação.");
            Console.WriteLine("[2] Consultar movimentações.");
            Console.WriteLine("[3] Consultar saldo.");
            Console.WriteLine("[4] Gastos por categoria.");
            Console.WriteLine("[5] Editar movimentação.");
            Console.WriteLine("[6] Remover movimentação.");
            Console.WriteLine("[0] Sair.");
            Console.WriteLine("==============================");

            Console.Write("\nEscolha uma opção: ");

            // Verifica se a opção digitada é um número inteiro.
            if (!int.TryParse(Console.ReadLine(), out opção))
            {
                opção = -1;
            }

            switch (opção)
            {
                case 1:
                {
                    Console.WriteLine("\n==============================");
                    Console.WriteLine("CADASTRO DE MOVIMENTAÇÃO");
                    Console.WriteLine("==============================");

                    Console.Write("\nDescrição: ");
                    string descrição = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(descrição))
                    {
                        Console.WriteLine("A descrição não pode ficar vazia!");
                        break;
                    }

                    Console.Write("Valor: R$ ");

                    if (!double.TryParse(
                        Console.ReadLine(),
                        NumberStyles.Number,
                        CultureInfo.GetCultureInfo("pt-BR"),
                        out double valor) || valor <= 0)
                    {
                        Console.WriteLine("Valor inválido! Digite um número maior que zero.");
                        break;
                    }

                    Console.Write("Data (dd/mm/aaaa): ");

                    if (!DateTime.TryParseExact(
                        Console.ReadLine(),
                        "dd/MM/yyyy",
                        CultureInfo.GetCultureInfo("pt-BR"),
                        DateTimeStyles.None,
                        out DateTime data))
                    {
                        Console.WriteLine("Data inválida!");
                        break;
                    }

                    Console.Write("Categoria: ");
                    string categoria = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(categoria))
                    {
                        Console.WriteLine("A categoria não pode ficar vazia!");
                        break;
                    }

                    Console.WriteLine("\n[1] Receita");
                    Console.WriteLine("[2] Despesa");
                    Console.Write("Tipo: ");

                    string tipo = Console.ReadLine() switch
                    {
                        "1" => "Receita",
                        "2" => "Despesa",
                        _ => ""
                    };

                    if (tipo == "")
                    {
                        Console.WriteLine("Tipo inválido!");
                        break;
                    }

                    // Cria um novo objeto com os dados informados.
                    Lançamento lançamento = new Lançamento
                    {
                        Descrição = descrição.Trim(),
                        Valor = valor,
                        Data = data,
                        Categoria = categoria.Trim(),
                        Tipo = tipo
                    };

                    carteira.AdicionarLançamento(lançamento);

                    Console.WriteLine("\nMovimentação cadastrada com sucesso!");
                    break;
                }

                case 2:
                {
                    Console.WriteLine("\n==============================");
                    Console.WriteLine("SUAS MOVIMENTAÇÕES");
                    Console.WriteLine("==============================");

                    List<Lançamento> lançamentos = carteira.ConsultarLançamentos();

                    if (lançamentos.Count == 0)
                    {
                        Console.WriteLine("\nNenhuma movimentação cadastrada.");
                    }
                    else
                    {
                        foreach (Lançamento lançamento in lançamentos)
                        {
                            Console.WriteLine("\n------------------------------");
                            Console.WriteLine($"Descrição: {lançamento.Descrição}");
                            Console.WriteLine($"Valor: R$ {lançamento.Valor:F2}");
                            Console.WriteLine($"Data: {lançamento.Data:dd/MM/yyyy}");
                            Console.WriteLine($"Categoria: {lançamento.Categoria}");
                            Console.WriteLine($"Tipo: {lançamento.Tipo}");
                        }

                        Console.WriteLine("\n------------------------------");
                    }

                    break;
                }

                case 3:
                {
                    double saldo = carteira.CalcularSaldo();

                    Console.WriteLine("\n==============================");
                    Console.WriteLine("SALDO ATUAL");
                    Console.WriteLine("==============================");
                    Console.WriteLine($"Saldo atual: R$ {saldo:F2}");

                    break;
                }

                case 4:
                {
                    Dictionary<string, double> gastos =
                        carteira.CalcularGastosPorCategoria();

                    Console.WriteLine("\n==============================");
                    Console.WriteLine("GASTOS POR CATEGORIA");
                    Console.WriteLine("==============================");

                    if (gastos.Count == 0)
                    {
                        Console.WriteLine("\nNenhuma despesa cadastrada.");
                    }
                    else
                    {
                        foreach (KeyValuePair<string, double> gasto in gastos)
                        {
                            Console.WriteLine($"{gasto.Key}: R$ {gasto.Value:F2}");
                        }
                    }

                    break;
                }

                case 5:
                {
                    List<Lançamento> lançamentos = carteira.ConsultarLançamentos();

                    Console.WriteLine("\n==============================");
                    Console.WriteLine("EDITAR MOVIMENTAÇÃO");
                    Console.WriteLine("==============================");

                    if (lançamentos.Count == 0)
                    {
                        Console.WriteLine("\nNenhuma movimentação cadastrada.");
                        break;
                    }

                    // Exibe as movimentações disponíveis.
                    for (int i = 0; i < lançamentos.Count; i++)
                    {
                        Console.WriteLine($"{i + 1} - {lançamentos[i].Descrição} | R$ {lançamentos[i].Valor:F2}");
                    }

                    Console.Write("\nDigite o número da movimentação que deseja editar: ");

                    if (!int.TryParse(Console.ReadLine(), out int índice) ||
                        índice < 1 || índice > lançamentos.Count)
                    {
                        Console.WriteLine("Número inválido!");
                        break;
                    }

                    Console.Write("Nova descrição: ");
                    string descrição = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(descrição))
                    {
                        Console.WriteLine("A descrição não pode ficar vazia!");
                        break;
                    }

                    Console.Write("Novo valor: R$ ");

                    if (!double.TryParse(
                        Console.ReadLine(),
                        NumberStyles.Number,
                        CultureInfo.GetCultureInfo("pt-BR"),
                        out double valor) || valor <= 0)
                    {
                        Console.WriteLine("Valor inválido!");
                        break;
                    }

                    Console.Write("Nova data (dd/mm/aaaa): ");

                    if (!DateTime.TryParseExact(
                        Console.ReadLine(),
                        "dd/MM/yyyy",
                        CultureInfo.GetCultureInfo("pt-BR"),
                        DateTimeStyles.None,
                        out DateTime data))
                    {
                        Console.WriteLine("Data inválida!");
                        break;
                    }

                    Console.Write("Nova categoria: ");
                    string categoria = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(categoria))
                    {
                        Console.WriteLine("A categoria não pode ficar vazia!");
                        break;
                    }

                    Console.WriteLine("\n[1] Receita");
                    Console.WriteLine("[2] Despesa");
                    Console.Write("Novo tipo: ");

                    string tipo = Console.ReadLine() switch
                    {
                        "1" => "Receita",
                        "2" => "Despesa",
                        _ => ""
                    };

                    if (tipo == "")
                    {
                        Console.WriteLine("Tipo inválido!");
                        break;
                    }

                    // Cria a movimentação atualizada.
                    Lançamento novoLançamento = new Lançamento
                    {
                        Descrição = descrição.Trim(),
                        Valor = valor,
                        Data = data,
                        Categoria = categoria.Trim(),
                        Tipo = tipo
                    };

                    // Atualiza a movimentação escolhida.
                    carteira.EditarLançamento(índice - 1, novoLançamento);

                    Console.WriteLine("\nMovimentação editada com sucesso!");
                    break;
                }

                case 6:
                {
                    List<Lançamento> lançamentos = carteira.ConsultarLançamentos();

                    Console.WriteLine("\n==============================");
                    Console.WriteLine("REMOVER MOVIMENTAÇÃO");
                    Console.WriteLine("==============================");

                    if (lançamentos.Count == 0)
                    {
                        Console.WriteLine("\nNenhuma movimentação cadastrada.");
                        break;
                    }

                    // Exibe as movimentações disponíveis.
                    for (int i = 0; i < lançamentos.Count; i++)
                    {
                        Console.WriteLine($"{i + 1} - {lançamentos[i].Descrição} | R$ {lançamentos[i].Valor:F2}");
                    }

                    Console.Write("\nDigite o número da movimentação que deseja remover: ");

                    if (!int.TryParse(Console.ReadLine(), out int índice) ||
                        índice < 1 || índice > lançamentos.Count)
                    {
                        Console.WriteLine("Número inválido!");
                        break;
                    }

                    carteira.RemoverLançamento(índice - 1);

                    Console.WriteLine("\nMovimentação removida com sucesso!");
                    break;
                }

                case 0:
                {
                    Console.WriteLine("\n==============================");
                    Console.WriteLine("OBRIGADO POR UTILIZAR. ATÉ A PRÓXIMA!");
                    Console.WriteLine("==============================");
                    Console.WriteLine("Encerrando o programa...");
                    break;
                }

                default:
                {
                    Console.WriteLine("\nOpção não existente! Tente novamente.");
                    break;
                }
            }

            if (opção != 0)
            {
                Console.WriteLine("\nPressione qualquer tecla para continuar...");
                Console.ReadKey();
            }
        }
    }
}