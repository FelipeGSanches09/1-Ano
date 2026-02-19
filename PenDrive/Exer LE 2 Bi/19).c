#include <stdio.h>
#include <stdlib.h>

int main(int argc, char *argv[])
{
  int cont;
  float n1, n2, r;
  printf ("Digite um numero\n");
  scanf ("%f", &n1);
  printf ("Digite outro numero\n");
  scanf ("%f", &n2);
  cont=1;
  r=0;
  while (cont<=n1)
  {
        r=r+n2;
        cont++;
  }
  printf ("%.2f vezes %.2f e %.2f\n", n1, n2, r);      
  system("PAUSE");	
  return 0;
}
