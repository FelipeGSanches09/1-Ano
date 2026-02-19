#include <stdio.h>
#include <stdlib.h>
#include <string.h>

int main(int argc, char *argv[])
{
    int maxO, maxL, maxM, cont, cont2, conta=0, auxO, auxL, auxF=0;
    char strO[100], letra[100], muda[100], strF[100];
    
    printf ("Digite uma string de ate 100 caracteres\n");
    gets(strO);
    printf ("Digite uma substring\n");
    gets (letra);
    printf ("Digite uma substring para mudar\n");
    gets (muda);
    maxO = strlen(strO);
    maxL = strlen(letra);
    maxM = strlen(muda);
    
    for (cont=0;cont<maxO;cont++){
        strO[cont] = tolower(strO[cont]);
    }
    for (cont=0;cont<maxL;cont++){
        letra[cont] = tolower(letra[cont]);
    }
     for (cont=0;cont<maxL;cont++){
        muda[cont] = tolower(muda[cont]);
    }
    
    for (cont=0;cont<maxO;cont++){
        auxO = cont;
        auxL = 0;
        while (auxL < maxL && strO[auxO] == letra[auxL]){
              auxO++;
              auxL++;
        }
        if (auxL == maxL){
                 
           for (cont2 = 0; cont2 < maxM; cont2++){
                strF[auxF] = muda[cont2];
                auxF++;   
           }
           cont += 1; 
        } else{
               strF[auxF] = strO[cont];
               auxF++;
        }
    }
    puts(strF);
    
    
    
  
  system("PAUSE");	
  return 0;
}
