using System;
using System.Collections.Generic;
using System.Threading;
class Labirinto
{
    private const int limit = 15;

    static void mostrarLabirinto(char[,] array)
    {
        for (int i = 0; i < limit; i++)
        {
            Console.WriteLine();
            for (int j = 0; j < limit; j++)
            {
                Console.Write($" {array[i, j]} ");
            }
        }
        Console.WriteLine();
    }

    static void criaLabirinto(char[,] meuLab)
    {
        Random random = new Random();
        for (int i = 0; i < limit; i++)
        {
            for (int j = 0; j < limit; j++)
            {
                meuLab[i, j] = random.Next(4) == 1 ? '|' : '.';
            }
        }

        for (int i = 0; i < limit; i++)
        {
            meuLab[0, i] = '*';
            meuLab[limit - 1, i] = '*';
            meuLab[i, 0] = '*';
            meuLab[i, limit - 1] = '*';
        }

        int x = random.Next(limit);
        int y = random.Next(limit);
        meuLab[x, y] = 'Q'; 
    }

    static void resolveLabirinto(char[,] labirinto, int i, int j)
    {
        Stack<int> pilha_i = new Stack<int>();
        Stack<int> pilha_j = new Stack<int>();
        bool encontrou = false;

        while (!encontrou)
        {
       
            //MARCAR CAMINHO COM UM x
            if (labirinto[i, j] != 'Q')
                labirinto[i, j] = 'x';

            //ENCONTRAR O QUEIJO
            if (labirinto[i, j] == 'Q')
            {
                encontrou = true;
                Console.Clear();
                mostrarLabirinto(labirinto);
                Console.WriteLine($"\nQueijo encontrado em ({i},{j})!");
                return;
            }

            bool moveu = false;

            //DIREITA
            //VARIOS PARAMETROS O PRIMEIRO PRA NAO PASSAR O TAMANHO LIMITE
            //SEGUNDO PRA CONFERIR SEM TA NO LIMITE DA MATRIZ 
            //OS DOIS PARAMETROS TEM QUE SER VERDADEIRO PRA ELE ANDAR
            //TERCEIRO PRA CASO ENCONTRAR O QUEIJO
            if (j + 1 < limit && (labirinto[i, j + 1] == '.' || labirinto[i, j + 1] == 'Q'))
            {
                pilha_i.Push(i); 
                pilha_j.Push(j);
                j++;
                moveu = true;
            }
            // BAIXO
            else if (i + 1 < limit && (labirinto[i + 1, j] == '.' || labirinto[i + 1, j] == 'Q'))
            {
                pilha_i.Push(i); 
                pilha_j.Push(j);
                i++;
                moveu = true;
            }
            // ESQUERDA
            else if (j - 1 >= 0 && (labirinto[i, j - 1] == '.' || labirinto[i, j - 1] == 'Q'))
            {
                pilha_i.Push(i); 
                pilha_j.Push(j);
                j--;
                moveu = true;
            }
            // CIMA
            else if (i - 1 >= 0 && (labirinto[i - 1, j] == '.' || labirinto[i - 1, j] == 'Q'))
            {
                pilha_i.Push(i); 
                pilha_j.Push(j);
                i--;
                moveu = true;
            }

            // SE NÃO CONSEGUIR ANDAR ELA VOLTA NUM POP
            //BACKTRACKING
            if (!moveu)
            {
                if (pilha_i.Count > 0)
                {
                    i = pilha_i.Pop();
                    j = pilha_j.Pop();
                }
                else
                {
                    Console.Clear();
                    mostrarLabirinto(labirinto);
                    Console.WriteLine("\nNão foi possível encontrar o queijo.");
                    return;
                }
            }

            Thread.Sleep(150);
            Console.Clear();
            mostrarLabirinto(labirinto);
        }
    }


    static void Main(string[] args)
    {
        char[,] maze = new char[limit, limit];
        int x, y;
        criaLabirinto(maze);
        mostrarLabirinto(maze);
        Console.WriteLine("\nPosições iniciais (linha):");
        x = Convert.ToInt32( Console.ReadLine());
        Console.WriteLine("\nPosições iniciais (coluna):");
        y = Convert.ToInt32(Console.ReadLine());
        resolveLabirinto(maze, x, y);
        Console.ReadKey();
    }
}