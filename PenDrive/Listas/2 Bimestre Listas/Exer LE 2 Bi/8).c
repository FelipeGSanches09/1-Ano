#include <stdio.h>
#include <stdlib.h>

int main(int argc, char *argv[])
{
  int cont, n1, r, aux, s;
  puts ("Estrutura For\n");
  printf ("Digite um numero inteiro e positivo\n");
  scanf ("%i", &n1);
  r=1;
  aux=0;
  for (cont=2; cont<=n1; cont=cont+2)
  {
      s= aux+(r-cont);
      aux=s;
      r= r+2;
  }
  printf ("%i e o resultado da soma\n", s);

  puts ("Estrutura While\n");
  printf ("Digite um numero inteiro e positivo\n");
  scanf ("%i", &n1);
  r=1;
  aux=0;
  cont=2;
  while (cont<=n1)
  {
      s= aux+(r-cont);
      aux=s;
      r= r+2;
      cont=cont+2;
  }
  printf ("%i e o resultado da soma\n", s);
  
  puts ("Estrutura Do While\n");
  printf ("Digite um numero inteiro e positivo\n");
  scanf ("%i", &n1);
  r=1;
  aux=0;
  cont=2;
  do
  {
      s= aux+(r-cont);
      aux=s;
      r= r+2;
      cont=cont+2;
  } while (cont<=n1);
  printf ("%i e o resultado da soma\n", s);
  system("PAUSE");	
  return 0;
}
