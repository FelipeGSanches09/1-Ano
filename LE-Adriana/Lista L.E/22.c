#include <stdio.h>
#include <stdlib.h>



int main(int argc, char *argv[]) {
	int A, B, C;
	printf ("Digite um numero inteiro com dois digitos:");
	scanf ("%i", &A);
	B= (A/10);
	C= (A%10);
	printf ("Dezena: %i", B);
	printf ("Unidade: %i", C);
	return 0;
}
