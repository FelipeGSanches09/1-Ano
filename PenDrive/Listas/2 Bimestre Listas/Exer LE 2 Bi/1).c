#include <stdio.h>
#include <stdlib.h>

int main(int argc, char *argv[])
{
  int cont, n1, par;
  
    puts ("Estrutura For\n");
    printf ("Digite um numero:\n");
    scanf ("%i", &n1);
    for (cont=1; cont<=n1; cont++)
    {
        par= cont%2;
        if (par==0)
        {
            printf ("%i e par\n", cont);
        }
    }
    
    
    puts ("Estrutura While\n");  
    printf ("Digite um numero:\n");
    scanf ("%i", &n1);
    cont=1;
    while (cont<=n1) 
    {
        par= cont%2;
        if (par==0)
        {
            printf ("%i e par\n", cont);
        }
        cont=cont+1;
    }
    
    puts ("Estrutura Do While"); 
    printf ("Digite um numero:\n");
    scanf ("%i", &n1);
    cont=1;
    do
     {
        par= cont%2;
        if (par==0)
        {
            printf ("%i e par\n", cont);
        }
        cont=cont+1;
    } while(cont<=n1);
          
    
  system("PAUSE");	
  return 0;
}
