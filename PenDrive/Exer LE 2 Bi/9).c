#include <stdio.h>
#include <stdlib.h>
#include <math.h>

int main(int argc, char *argv[])
{
  int cont, n1, r;
  float s;
  puts ("Estrutura For\n");
  printf ("Digite um numero inteiro e positivo\n");
  scanf ("%i", &n1);
  r=1;
  for (cont=2; cont<=n1; cont++)
  {
      s= r + sqrt(cont);
      r=s;
  }
  printf ("%f e o resultado da soma\n", s);
  
  puts ("Estrutura While\n");
  printf ("Digite um numero inteiro e positivo\n");
  scanf ("%i", &n1);
  r=1;
  cont=2;
  while (cont<=n1)
  {
      s= r + sqrt(cont);
      r=s;
      cont++;
  }
  printf ("%f e o resultado da soma\n", s);
  
  puts ("Estrutura Do While\n");
  printf ("Digite um numero inteiro e positivo\n");
  scanf ("%i", &n1);
  r=1;
  cont=2;
  do
  {
      s= r+sqrt(cont);
      r=s;
      cont=cont+1;
  } while (cont<=n1);
  printf ("%f e o resultado da soma\n", s);


 
  system("PAUSE");	
  return 0;
}
