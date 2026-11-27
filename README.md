# 🎯 Jogo de Adivinhação

Um jogo de console simples feito em **C#**, em que você tenta adivinhar um número secreto sorteado pelo computador. A cada palpite, o jogo diz se o número secreto é **maior** ou **menor**, até você acertar ou esgotar as tentativas.

## 📋 Funcionalidades

- **3 níveis de dificuldade**, cada um com um intervalo diferente de números
- **Dicas a cada palpite**: o jogo informa se o número secreto é maior ou menor
- **Limite de tentativas** calculado de forma justa para cada nível
- **Contador de tentativas**, exibido quando você acerta
- **Jogar novamente** sem precisar reiniciar o programa

## 🎮 Níveis de dificuldade

| Nível | Intervalo | Tentativas máximas |
|:-----:|:---------:|:------------------:|
| 1     | 1 a 10    | 4                  |
| 2     | 1 a 100   | 7                  |
| 3     | 1 a 1000  | 10                 |

### Como o limite de tentativas é calculado?

O número máximo de tentativas é dado por:

```
maxTentativas = ⌈log₂(N)⌉
```

onde `N` é o maior número do intervalo. Esse é o número de palpites de que você precisa, no pior caso, usando a estratégia de **busca binária**: sempre chutar o número do meio do intervalo que ainda resta. Ou seja, com a estratégia certa, sempre dá para vencer! 😉

## 🚀 Como executar

### Pré-requisitos

- [.NET SDK](https://dotnet.microsoft.com/download) 6.0 ou superior (o código usa *top-level statements* e `Random.Shared`)

### Passo a passo

1. Crie um novo projeto de console (se ainda não tiver um):
   ```bash
   dotnet new console -n JogoAdivinhacao
   cd JogoAdivinhacao
   ```
2. Substitua o conteúdo do `Program.cs` pelo código do jogo.
3. Execute:
   ```bash
   dotnet run
   ```

## 🕹️ Como jogar

1. Escolha a dificuldade digitando `1`, `2` ou `3`.
2. Digite seu palpite e pressione **Enter**.
3. Siga as dicas ("maior" ou "menor") para chegar ao número secreto.
4. Ao final, responda `s` para jogar novamente ou `n` para sair.

### Exemplo de partida

```
Bem vindo ao JOGO DE ADIVINHAÇÃO!
O jogo possui 3 níveis de dificuldade, escolha 1 deles digitando 1, 2 ou 3
2
Tente adivinhar o valor aleatório de 1-100
Você tem até 7 tentativas.
50
O número secreto é maior que seu palpite (50)
75
O número secreto é menor que seu palpite (75)
62
O número secreto é maior que seu palpite (62)
68
Você acertou o número secreto (68) !!!
Você tentou 4 vezes até acertar.
Jogar novamente (s/n)?
n
Você encerrou o jogo.
```

## ⚠️ Limitações conhecidas

- A entrada não é validada: digitar algo que não seja um número (por exemplo, uma letra ou deixar em branco) faz o programa encerrar com erro. Uma melhoria possível é usar `int.TryParse` no lugar de `int.Parse`.
- Na pergunta "Jogar novamente", qualquer resposta diferente de `n` continua o jogo.

## 💡 Ideias de melhorias

- Validar as entradas do usuário com `int.TryParse`
- Extrair a lógica repetida de cada nível para um único método, recebendo o intervalo como parâmetro
- Avisar quando o palpite estiver fora do intervalo do nível
- Guardar um placar com o melhor desempenho de cada nível

## 🛠️ Tecnologias

- C#
- .NET
