#include <stdio.h>
#include <stdlib.h>

int main(int argc, char *argv[])
{
  int cont, n1, primo, x_div;
  
  puts ("Estrutura For\n");
  printf ("Digite um numero positivo:\n");
  scanf ("%i", &n1);
  x_div=0;
  for (cont=1; cont<=n1; cont++)
  { 
      primo= n1%cont;
      if (primo==0)
      {
         x_div= x_div+1;
      }
  }
  if (x_div==2)
  {
     printf ("%i e primo\n", n1);
  }
  else
  {
      printf ("%i nao e primo\n", n1);
  }
  
  puts ("Estrutura While\n");
  printf ("Digite um numero positivo:\n");
  scanf ("%i", &n1);
  cont=1;
  x_div=0;
  while (cont<=n1)
  { 
      primo= n1%cont;
      if (primo==0)
      {
         x_div= x_div+1;
      }
      cont=cont+1;
  }
  if (x_div==2)
  {
     printf ("%i e primo\n", n1);
  }
  else
  {
      printf ("%i nao e primo\n", n1);
  }
      
  puts ("Estrutura Do While\n");
  printf ("Digite um numero positivo:\n");
  scanf ("%i", &n1);
  cont=1;
  x_div=0;
  do
  { 
      primo= n1%cont;
      if (primo==0)
      {
         x_div= x_div+1;
      }
      cont=cont+1;
  } while (cont<=n1);
  if (x_div==2)
  {
     printf ("%i e primo\n", n1);
  }
  else
  {
      printf ("%i nao e primo\n", n1);
  }
  system("PAUSE");	
  return 0;
}
