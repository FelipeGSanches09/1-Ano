#include <stdio.h>
#include <stdlib.h>

int main(int argc, char *argv[])
{

  int n[5][5], X, contC, contL, s_n = 0;
  
  for (contC=0; contC<5;contC++){
     for (contL=0; contL<5;contL++){
        printf ("Digite um valor\n");
        scanf ("%i", &n[contL][contC]); 
     }     
  }
  printf ("Digite um numero\n");
  scanf ("%i", &X);
  
  for (contC=0; contC<5;contC++){
     for (contL=0; contL<5;contL++){
        if (X == n[contL][contC]){
           printf ("\n%i encontrado \n Linha: %i  Coluna: %i\n", n[contL][contC], contL, contC);
           s_n = s_n + 1;
        }else if (s_n < 1 && contC == 4 && contL == 4){
                 printf ("%i nao encontrado\n", X);
              }
     }     
  }
  
  
  system("PAUSE");	
  return 0;
}
