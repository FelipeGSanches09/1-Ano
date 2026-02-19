#include <stdio.h>
#include <stdlib.h>

int main(int argc, char *argv[])
{
  int K[5][4], R[5], contL, contC;
  
  for (contC=0;contC<4;contC++){
      for (contL=0;contL<5;contL++){
          printf ("Digite um numero\n");
          scanf ("%i", &K[contL][contC]);
          R[contL] = 0;
      }
  }
  
  for (contL=0;contL<5;contL++){
      for (contC=0;contC<4;contC++){
          R[contL] = R[contL] + K[contL][contC];
      }
  }
  

  for (contL=0;contL<5;contL++){
  
          printf ("\n Soma da Linha: %i = %i",contL, R[contL]);
      
  }
    
  system("PAUSE");	
  return 0;
}
