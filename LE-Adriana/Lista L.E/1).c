 #include <stdio.h>
#include <stdlib.h>


int main(int argc, char *argv[]) {
	 float P,Cm;
	 printf("Digite o comprimento em polegadas:");
	 scanf ("%f",&P);
	 Cm=P*2.54;
	 printf ("Convertido para %f cm.", Cm);
	
	return 0;
}

