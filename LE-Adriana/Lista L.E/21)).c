#include <stdio.h>
#include <stdlib.h>



int main(int argc, char *argv[]) {
	float h, L, P;
	printf ("Digite a largura em cm:");
	scanf ("%f",&L);
	printf ("Digite a altura em cm:");
	scanf ("%f",&h);
	P=(2*(L+h));
	printf ("Perimetro do retangulo: %f cm²", P);
	return 0;
}
