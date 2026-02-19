#include <stdio.h>
#include <stdlib.h>

int main(int argc, char *argv[])
{
  int cont, r1, r2, f;
  puts ("Estrutura Para\n");
  r1=0;
  r2=1;
  for (cont=1; cont<=15; cont++)
  {
      if (cont==1)
      {
         printf ("%i\n", r2);
      }
      else{
      f=r1+r2;
      printf ("%i\n", f);
      r1=r2;
      r2=f;
      }
  }   
  
  puts ("Estrutura While\n");
  r1=0;
  r2=1;
  cont=1;
  while (cont<=15)
  {
      if (cont==1)
      {
         printf ("%i\n", r2);
      }
      else{
      f=r1+r2;
      printf ("%i\n", f);
      r1=r2;
      r2=f;
      }
      cont++;
  }
  
  puts ("Estrutura Do While\n");
  r1=0;
  r2=1;
  cont=1;
  do
  {
      if (cont==1)
      {
         printf ("%i\n", r2);
      }
      else{
      f=r1+r2;
      printf ("%i\n", f);
      r1=r2;
      r2=f;
      }
      cont++;
  } while (cont<=15);
  system("PAUSE");	
  return 0;
}
