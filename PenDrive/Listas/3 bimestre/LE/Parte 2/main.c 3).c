#include <stdio.h>
#include <stdlib.h>
#include <string.h>

int main(int argc, char *argv[])
{
   char strO[100], certo, inverso, qtd;
   int  cont, x;
   
   printf ("Digite uma palavra com ate 100 caracteres\n");
   gets (strO);
   qtd = strlen(strO);
   x=0;
   for (cont=0;cont < qtd;cont++){
        certo = strO[cont];
        inverso = strO[qtd - 1- cont];
   }
   if (certo == inverso){
      printf ("Palindromo\n");                 
   } else{
       printf ("Nao eh Palindromo\n");   
   }
   printf ("\n");
   
  
  system("PAUSE");	
  return 0;
}
