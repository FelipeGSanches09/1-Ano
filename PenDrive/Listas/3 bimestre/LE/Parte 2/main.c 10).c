#include <stdio.h>
#include <stdlib.h>

int main(int argc, char *argv[])
{
    char str1[100], str2[100], strF[200], cont;
    printf ("Digite um string com ate 100 caracteres\n");
    gets(str1);
    printf ("Digite outra string com ate 100 caracteres\n");
    gets(str2);
    strcpy(strF,str1);
    strcat(strF,str2);
    puts(strF);
  
  system("PAUSE");	
  return 0;
}
