#include <stdio.h>
#include <stdlib.h>

int main(int argc, char *argv[])
{
    int cont;
    float nota1, nota2, media;
    puts ("Estrutura For\n");
    for (cont=1; cont<=40; cont++)
    {
        printf ("Digite a nota da avaliacao:\n");
        scanf ("%f", &nota1);
        printf ("Digite a nota da AT:\n");
        scanf ("%f", &nota2);
        media= (nota1+nota2)/2;
        printf ("A media do aluno %i  e %.2f\n", cont, media);
    }
    
    puts ("Estrutura While\n");
    cont=1;
    while (cont<=40)
    {
        printf ("Digite a nota da avaliacao:\n");
        scanf ("%f", &nota1);
        printf ("Digite a nota da AT:\n");
        scanf ("%f", &nota2);
        media= (nota1+nota2)/2;
        printf ("A media do aluno %i  e %.2f\n", cont, media);
        cont=cont+1;
    } 
    
    puts ("Estrutura Do While\n");
    cont=1;
    do
    {
        printf ("Digite a nota da avaliacao:\n");
        scanf ("%f", &nota1);
        printf ("Digite a nota da AT:\n");
        scanf ("%f", &nota2);
        media= (nota1+nota2)/2;
        printf ("A media do aluno %i  e %.2f\n", cont, media);
        cont=cont+1;
    } while (cont<=40);      

    
  system("PAUSE");	
  return 0;
}
