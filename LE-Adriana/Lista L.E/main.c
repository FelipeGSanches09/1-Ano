#include <stdio.h>
#include <stdlib.h>

int main(int argc, char *argv[])
{
  float Km, l, Km_l;
  printf ("Digite a distancia percorrida em km:");
  scanf ("%f",&Km);
  printf ("\nDigite a quantidade de combustível gasto, em l:");
  scanf ("%f",&l);
  Km_l= Km/l;
  printf ("O consumo do automovel foi de %f km/l.", Km_l);
  system("PAUSE");	
  return 0;
}
