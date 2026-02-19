#include <stdio.h>
#include <stdlib.h>
int main(int argc, char *argv[])
{
    char A[4][4];
    int contC,contL;
    
    for (contL=0;contL<4;contL++){
        for (contC=0;contC<4;contC++){
            printf ("Digite um caractere\n");
            scanf (" %c",&A[contL][contC]);  
        }  
    }
    
    printf ("Caracteres na diagonal principal\n");
    for (contL=0;contL<4;contL++){
        printf ("%c\n",A[contL][contL]); 
    }
    
    
  
  system("PAUSE");	
  return 0;
}
