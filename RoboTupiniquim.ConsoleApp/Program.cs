static void Main()
{
    int x = 1;
    int y = 2;
    char direcao = 'N';
    string comando = "EMEMEMEMM";

    Console.WriteLine("Digite as instruções:");

    char[] instrucoes = comando.ToCharArray();

    foreach (char instrucao in instrucoes)
    {
        if (instrucao == 'E')
        {
            if (direcao == 'N')
            {
                direcao = 'O';
            }
            else if (direcao == 'O')
            {
                direcao = 'S';
            }
            else if (direcao == 'S')
            {
                direcao = 'L';
            }
            else
            {
                direcao = 'N';
            }

        }

        if (instrucao == 'D')
        {
            if (direcao == 'N')
            {
                direcao = 'L';
            }
            else if (direcao == 'L')
            {
                direcao = 'S';
            }
            else if (direcao == 'S')
            {
                direcao = 'O';
            }
            else
            {
                direcao = 'N';
            }

        }

        if (instrucao == 'M')
        {
            if (direcao == 'N')
            {

                y++;
            }
            if (direcao == 'S')
            {
                y--;
            }

            if (direcao == 'O')
            {

                x--;
            }
            if (direcao == 'L')
            {
                x++;

            }
        }


    }
    ;

    System.Console.WriteLine($"Os valores de X e Y são: {x}, {y} e a direção é: {direcao}");



}

Main();