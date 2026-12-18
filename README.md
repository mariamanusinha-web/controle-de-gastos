
Controle de Gastos

Sobre o projeto

O Controle de Gastos é um sistema desenvolvido em C# que permite organizar e acompanhar movimentações financeiras, registrando receitas e despesas de forma simples por meio de um menu interativo no terminal.

Funcionalidades

- Cadastro de receitas e despesas.
- Consulta dos lançamentos registrados.
- Cálculo e exibição do saldo atual.
- Visualização dos gastos separados por categoria.
- Edição de lançamentos existentes.
- Remoção de lançamentos.
- Validação de dados, como valores, datas e campos obrigatórios.
- Limpeza automática da tela ao retornar ao menu principal.

Tecnologias utilizadas

- C#
- .NET
- Aplicação de console.

Organização do projeto

- "Program.cs": contém o menu principal e a interação com o usuário.
- "Lancamento.cs": define a classe de lançamento e suas propriedades.
- "Carteira.cs": reúne os métodos responsáveis pelo gerenciamento dos lançamentos e pelos cálculos financeiros.

Como executar

1. Abra o projeto no Visual Studio ou no VS Code.
2. Abra o terminal na pasta do projeto.
3. Execute o comando:

dotnet run

Observação

Os lançamentos são armazenados temporariamente durante a execução do programa. Ao encerrar o sistema, os dados cadastrados não são salvos permanentemente.

O projeto também passou por testes de funcionamento e validação, incluindo situações como datas inválidas, valores negativos e campos vazios.

Objetivo

O objetivo do projeto é aplicar os conhecimentos de programação em C#, utilizando classes, métodos, listas, estruturas condicionais e validações para desenvolver uma aplicação prática de controle financeiro.
