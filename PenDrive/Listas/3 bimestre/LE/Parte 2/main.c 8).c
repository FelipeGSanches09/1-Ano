#include <stdio.h>
#include <stdlib.h>
#include <string.h>

int main(int argc, char *argv[])
{
    int maxO, maxL, cont, conta=0, auxO, auxL;
    char strO[100], letra[100];
    
    printf ("Digite uma string de ate 100 caracteres\n");
    gets(strO);
    printf ("Digite uma substring\n");
    gets (letra);
    
    maxO = strlen(strO);
    maxL = strlen(letra);
    
    for (cont=0;cont<maxO;cont++){
        strO[cont] = tolower(strO[cont]);
    }
    for (cont=0;cont<maxL;cont++){
        letra[cont] = tolower(letra[cont]);
    }
    
    for (cont=0;cont<maxO;cont++){
        auxO = cont;
        auxL = 0;
        while (auxL < maxL && strO[auxO] == letra[auxL]){
              auxO++;
              auxL++;
        }
        if (auxL == maxL){
           conta++; 
        }
    }
    printf ("Num ocorrencias %i\n",conta);
    
    
    
  
  system("PAUSE");	
  return 0;
}
