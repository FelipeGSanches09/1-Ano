#include <stdio.h>
#include <stdlib.h>
#include <string.h>
int main(int argc, char *argv[])
{
    char s[100], ch1,ch2;
    int cont, qtd; 
    
    printf ("Digite uma string com ate 100 caracteres\n");
    gets (s);
    printf ("\nDigite um caractere para ser substituido\n");
    scanf (" %c", &ch1);
    printf ("\nDigite um caractere\n");
    scanf (" %c", &ch2);
    qtd = strlen(s);
    for (cont=0;cont<qtd;cont++){
        if (s[cont] == ch1){
           s[cont] = ch2; 
                    
        }   
    } 
    
    printf ("\nString com os caracteres trocados\n");
    puts (s);
    
    
  
  system("PAUSE");	
  return 0;
}
