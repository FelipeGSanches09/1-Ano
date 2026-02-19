#include <stdio.h>
#include <stdlib.h>

int main(int argc, char *argv[])
{
  int cont;
  float n1, n2, r;
  cont=0;
  printf ("Digite um numero\n");
  scanf ("%f", &n1);
  printf ("Digite outro numero\n");
  scanf ("%f", &n2);
  if (n2==0 || n1==0)
  {
     printf ("Erro divisor ou dividendo nao pode ser 0");
     while (n1==0 || n2==0)
     {
            printf ("Digite um numero\n");
            scanf ("%f", &n1);
            printf ("Digite outro numero\n");
            scanf ("%f", &n2);
     }  
  }  
  printf ("%.2f dividido %.2f e", n1, n2);
  r=n1;
  while (r>=n2)
  {
        r=r-n2;
        cont++;
  }     
  printf (" %.2i", cont);
  system("PAUSE");	
  return 0;
}
