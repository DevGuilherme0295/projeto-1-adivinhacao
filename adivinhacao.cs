using System.Runtime.ConstrainedExecution;

Random random = new Random();


System.Console.WriteLine("Bem vindo ao JOGO DE ADIVINHAÇÃO!");

bool jogar = true;

do
{
    int tentativas = 1;
    System.Console.WriteLine("O jogo possui 3 níveis de dificuldade, escolha 1 deles digitando 1, 2 ou 3");

    int dificuldade = int.Parse(Console.ReadLine());
    if (dificuldade == 1)
    {
        int secreto = Random.Shared.Next(1, 11);
        System.Console.WriteLine("Tente adivinhar o valor aleatório de 1-10");

        int maxTentativas = (int)Math.Ceiling(Math.Log2(10));
        System.Console.WriteLine($"Você tem até {maxTentativas} tentativas.");

        bool acertou = false;

        while (acertou == false)
        {
            int palpite = int.Parse(Console.ReadLine());

            if (palpite == secreto)
            {
                System.Console.WriteLine($"Você acertou o número secreto ({secreto}) !!!");
                acertou = true;
            }
            else if (tentativas >= maxTentativas)
            {
                System.Console.WriteLine($"Você perdeu! O limite de tentativas era {maxTentativas}. O número secreto era {secreto}.");
                break;
            }
            else if (palpite < secreto)
            {
                System.Console.WriteLine($"O número secreto é maior que seu palpite ({palpite})");
                tentativas++;
            }
            else
            {
                System.Console.WriteLine($"O número secreto é menor que seu palpite ({palpite})");
                tentativas++;
            }
        }
        if (acertou == true)
        {
            System.Console.WriteLine($"Você tentou {tentativas} vezes até acertar.");
        }
    }
    else if (dificuldade == 2)
    {
        int secreto = Random.Shared.Next(1, 101);
        System.Console.WriteLine("Tente adivinhar o valor aleatório de 1-100");

        int maxTentativas = (int)Math.Ceiling(Math.Log2(100));
        System.Console.WriteLine($"Você tem até {maxTentativas} tentativas.");

        bool acertou = false;

        while (acertou == false)
        {
            int palpite = int.Parse(Console.ReadLine());

            if (palpite == secreto)
            {
                System.Console.WriteLine($"Você acertou o número secreto ({secreto}) !!!");
                acertou = true;
            }
            else if (tentativas >= maxTentativas)
            {
                System.Console.WriteLine($"Você perdeu! O limite de tentativas era {maxTentativas}. O número secreto era {secreto}.");
                break;
            }
            else if (palpite < secreto)
            {
                System.Console.WriteLine($"O número secreto é maior que seu palpite ({palpite})");
                tentativas++;
            }
            else
            {
                System.Console.WriteLine($"O número secreto é menor que seu palpite ({palpite})");
                tentativas++;
            }
        }
        if (acertou == true)
        {
            System.Console.WriteLine($"Você tentou {tentativas} vezes até acertar.");
        }
    }
    else if (dificuldade == 3)
    {
        int secreto = Random.Shared.Next(1, 1001);
        System.Console.WriteLine("Tente adivinhar o valor aleatório de 1-1000");

        int maxTentativas = (int)Math.Ceiling(Math.Log2(1000));
        System.Console.WriteLine($"Você tem até {maxTentativas} tentativas.");

        bool acertou = false;

        while (acertou == false)
        {
            int palpite = int.Parse(Console.ReadLine());

            if (palpite == secreto)
            {
                System.Console.WriteLine($"Você acertou o número secreto ({secreto}) !!!");
                acertou = true;
            }
            else if (tentativas >= maxTentativas)
            {
                System.Console.WriteLine($"Você perdeu! O limite de tentativas era {maxTentativas}. O número secreto era {secreto}.");
                break;
            }
            else if (palpite < secreto)
            {
                System.Console.WriteLine($"O número secreto é maior que seu palpite ({palpite})");
                tentativas++;
            }
            else
            {
                System.Console.WriteLine($"O número secreto é menor que seu palpite ({palpite})");
                tentativas++;
            }
        }
        if (acertou == true)
        {
            System.Console.WriteLine($"Você tentou {tentativas} vezes até acertar.");
        }
    }
    else
    {
        System.Console.WriteLine($"Você digitou o valor {dificuldade}, e ele não faz parte das dificuldades disponíveis.");
    }
    System.Console.WriteLine("Jogar novamente (s/n)?");
    char resposta = char.Parse(Console.ReadLine());

    if (resposta == 'n')
    {
        jogar = false;
        System.Console.WriteLine("Você encerrou o jogo.");
    }
} while (jogar == true);

