#include <stdio.h>
#include <stdlib.h>
#include <string.h>

int main(int argc, char *argv[])
{
   char strO[100], qtd, cont, x;
   
   printf ("Digite uma palavra com ate 100 caracteres\n");
   gets (strO);
   qtd = strlen(strO);
   x=0;
   for (cont=qtd-1;cont>=0;cont--){
       printf ("%c", strO[cont]);    
   }
   printf ("\n");
   
  
  system("PAUSE");	
  return 0;
}
