#include <stdio.h>
#include <stdlib.h>

int main(int argc, char *argv[])
{
  int A[3][2], B[2][3], contL, contC;
  
  for (contC=0;contC<2;contC++){
      for (contL=0;contL<3;contL++){
          printf ("Digite um numero\n");
          scanf ("%i", &A[contL][contC]);
      }
  }
  
  for (contC=0;contC<2;contC++){
      for (contL=0;contL<3;contL++){
          B[contC][contL] = A[contL][contC];
      }
  }
  
  printf ("Matriz A\n");
  for (contC=0;contC<2;contC++){
      for (contL=0;contL<3;contL++){
          printf ("\nLinha: %i  Coluna: %i\n %i",contL,contC, A[contL][contC]);
      }
  }
  
  printf ("Matriz B\n");
  for (contC=0;contC<3;contC++){
      for (contL=0;contL<2;contL++){
          printf ("\nLinha: %i  Coluna: %i\n %i",contL,contC, B[contL][contC]);
      }
  }
  
  
  
  
  
  system("PAUSE");	
  return 0;
}
