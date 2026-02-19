#include <stdio.h>
#include <stdlib.h>

int main(int argc, char *argv[])
{
  int cont, n1, maior, menor;
  float n2, media;
  for (cont=1; cont<=20; cont++)
  {
      printf ("Digite um numero\n");
      scanf ("%i", &n1);
      if (cont==1)
      {
         maior=n1;
         menor=n1;
      }
      n2= n1+n2;
      if (maior<n1)
      {
          maior=n1;
      }
      if (menor>n1)
      {
         menor=n1;
      }
  }
  media = n2/20;
  printf ("%i e o maior\n", maior);
  printf ("%i e o menor\n", menor);
  printf ("%f e a media\n", media);
  
  puts ("Estrutura While");
  menor=1;
  cont=1;
  while (cont<=20)
  {
      printf ("Digite um numero\n");
      scanf ("%i", &n1);
      n2= n1+n2;
      if (maior<n1)
      {
          maior=n1;
      }
      if (menor>n1)
      {
         menor=n1;
      }
      cont=cont+1;
  }
  media = n2/20;
  printf ("%i e o maior\n", maior);
  printf ("%i e o menor\n", menor);
  printf ("%f e a media\n", media);   
  
    puts ("Estrutura Do While");
  menor=1;
  cont=1;
  do
  {
      printf ("Digite um numero\n");
      scanf ("%i", &n1);
      n2= n1+n2;
      if (maior<n1)
      {
          maior=n1;
      }
      if (menor>n1)
      {
         menor=n1;
      }
      cont=cont+1;
  } while(cont<=20);  
  media = n2/20;
  printf ("%i e o maior\n", maior);
  printf ("%i e o menor\n", menor);
  printf ("%f e a media\n", media);             
      
      
  system("PAUSE");	
  return 0;
}
