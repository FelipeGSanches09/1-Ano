#include <stdio.h>
#include <stdlib.h>
#include <string.h>
int main(int argc, char *argv[])
{
    char s[100], ch1;
    int cont, qtd, x =0, aux=0;
    
    printf ("Digite uma string com ate 100 caracteres\n");
    gets (s);
    printf ("\nDigite um caractere\n");
    scanf (" %c", &ch1);
    qtd = strlen(s);
    int v[qtd];
    for (cont=0;cont<qtd;cont++){
        v[cont] = 0;
    }
    for (cont=0;cont<qtd;cont++){
        if (s[cont] == ch1 && cont == 0){
           v[x] = cont;
           x+=1;
           aux += 1;     
        }  else if (s[cont] == ch1){
           v[x] = cont;
           x+=1;               
        }   
        
    } 
    
    printf ("\nPosicoes com o caracter %c\n", ch1);
    for (cont=0;cont<qtd;cont++){
        if (cont == 0 && aux == 1){
           printf ("%i\n",v[cont]);
        }else if (v[cont] != 0){
           printf ("%i\n",v[cont]);
        }
    }
    
    
  
  system("PAUSE");	
  return 0;
}
