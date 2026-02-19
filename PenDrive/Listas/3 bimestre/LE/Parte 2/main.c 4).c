#include <stdio.h>
#include <stdlib.h>
#include <string.h>

int main(int argc, char *argv[])
{
    int max, cont, conta=0;
    char strO[100], letra;
    
    printf ("Digite uma string de ate 100 caracteres\n");
    gets(strO);
    printf ("Digite a letra que quer que conte\n");
    scanf (" %c", &letra);
    
    max = strlen(strO);
    for (cont=0;cont<max;cont++){
       if (strO[cont] == letra){
          conta += 1;         
       } 
    }
    printf ("Sua string tem %i %c\n",conta, letra);
    
    
    
  
  system("PAUSE");	
  return 0;
}
