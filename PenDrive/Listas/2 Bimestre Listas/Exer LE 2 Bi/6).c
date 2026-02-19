#include <stdio.h>
#include <stdlib.h>

int main(int argc, char *argv[])
{
  int cont, idade, x_idade;
  puts ("Estrutura For\n");
  x_idade=0;
  for (cont=1; cont<=10; cont++)
  {
      printf ("Digite uma idade:\n");
      scanf ("%i", &idade);
      if (idade>18)
      {
         x_idade++;
      }
  }
  printf ("%i pessoa(s) e(sao) maior(es) de 18 anos", x_idade);
  
  puts ("Estrutura While\n");
  x_idade=0;
  cont=1;
  while(cont<=10)
  {
      printf ("Digite uma idade:\n");
      scanf ("%i", &idade);
      if (idade>18)
      {
         x_idade++;
      }
      cont++;
  }
  printf ("%i pessoa(s) e(sao) maior(es) de 18 anos", x_idade);
  
   puts ("Estrutura Do While\n");
  x_idade=0;
  cont=1;
  do
  {
         
      printf ("Digite uma idade:\n");
      scanf ("%i", &idade);
      if (idade>18)
      {
         x_idade++;
      }
      cont++;
  } while(cont<=10); 
      
  printf ("%i pessoa(s) e(sao) maior(es) de 18 anos", x_idade);
  system("PAUSE");	
  return 0;
}
