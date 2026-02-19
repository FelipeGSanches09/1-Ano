#include <stdio.h>
#include <stdlib.h>

int main(int argc, char *argv[])
{
  int cont1, cont2, n1, impar;
  
    puts ("Estrutura For\n");
    for (cont1=1; cont1<=20; cont1++)
    {
        printf ("Digite um numero:\n");
        scanf ("%i", &n1);
        for (cont2=1; cont2<=n1; cont2++)
        {
            impar= cont2%2;
            if (impar==1)
            {
               printf ("%i e impar\n", cont2);
            }
        }
    }
    
    puts ("Estrutura While\n"); 
    cont1=1;
    while (cont1<=20)
    { 
          printf ("Digite um numero:\n");
          scanf ("%i", &n1);
          cont2=1;
          while (cont2<=n1) 
          {
                impar= cont2%2;
                if (impar==1)
                {
                   printf ("%i e impar\n", cont2);
                }
                cont2=cont2+1;
          }
          cont1=cont1+1;
    }
    
    puts ("Estrutura Do While");
    cont1=1;
    do 
    {
             printf ("Digite um numero:\n");
             scanf ("%i", &n1);
             cont2=1;
             do
             {
                     impar= cont2%2;
                     if (impar==1)
                     {
                        printf ("%i e impar\n", cont2);
                     }
             cont2=cont2+1;
             } while(cont2<=n1);
             cont1=cont1+1;
    } while (cont1<=20);
    
   
  system("PAUSE");	
  return 0;
}
