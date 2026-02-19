#include <stdio.h>
#include <stdlib.h>

int main(int argc, char *argv[])
{
    char str1[100], str2[100], strF[200];
    int cont, max1, max2,maxT, x=0;
    printf ("Digite um string com ate 100 caracteres\n");
    gets(str1);
    printf ("Digite outra string com ate 100 caracteres\n");
    gets(str2);
    max1 = strlen(str1);
    max2 = strlen(str2);
    for (cont=0; cont<max1;cont++){
        strF[x] = str1[cont];
        x +=2;  
    } 
    while (cont < max1){
          strF[x] = str1[cont];
          x++;
          cont++;      
    }
    x = 1;
    for (cont=0; cont<max2;cont++){
        strF[x] = str2[cont];
        x +=2;  
    } 
    while (cont < max2){
          strF[x] = str1[cont];
          x++;
          cont++;      
    }
    puts(strF);
  
  system("PAUSE");	
  return 0;
}

