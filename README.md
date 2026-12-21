Controle de Gastos

Projeto desenvolvido em C# com o objetivo de auxiliar no controle financeiro pessoal, permitindo registrar receitas e despesas, acompanhar o saldo e analisar os gastos.

Funcionalidades

- Cadastro de receitas e despesas.
- Registro de descrição, valor, data e categoria.
- Consulta de todos os lançamentos cadastrados.
- Edição individual de informações.
- Remoção de lançamentos com confirmação.
- Cálculo do saldo atual.
- Consulta de gastos por categoria.
- Padronização de categorias para evitar duplicações.
- Painel financeiro com receitas, despesas e saldo.
- Configuração de uma reserva financeira.
- Cálculo do valor disponível para gastar.
- Relatórios semanais, mensais e por período personalizado.
- Comparação de receitas e despesas entre períodos.
- Comparação dos gastos por categoria.
- Salvamento automático dos dados em arquivo JSON.
- Recuperação dos dados ao iniciar o programa.
- Interface no terminal com cores para facilitar a visualização.

Tecnologias utilizadas

- C#
- .NET 11
- Visual Studio Code
- JSON para armazenamento dos dados.

Como executar

1. Tenha o .NET 11 instalado.
2. Abra a pasta do projeto no Visual Studio Code.
3. Abra o terminal.
4. Execute o comando:

dotnet run

O menu principal será exibido no terminal.

Estrutura do projeto

- "Program.cs": contém o menu principal e a interação com o usuário.
- "Carteira.cs": gerencia os lançamentos e realiza os cálculos financeiros.
- "Lancamento.cs": representa as receitas e despesas.
- "Reserva.cs": gerencia o planejamento da reserva financeira.
- "Relatorio.cs": realiza os cálculos e comparações dos períodos.
- "Armazenamento.cs": salva e recupera os dados em JSON.

Armazenamento

Os lançamentos e as configurações da reserva são salvos automaticamente em um arquivo JSON, permitindo recuperar os dados ao executar o programa novamente.

Objetivo

Este projeto foi desenvolvido como prática de programação orientada a objetos, utilização de classes e métodos, validação de dados, manipulação de listas e armazenamento de informações em C#.
