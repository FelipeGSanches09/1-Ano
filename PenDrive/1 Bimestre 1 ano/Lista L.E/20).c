#include <stdio.h>
#include <stdlib.h>



int main(int argc, char *argv[]) {
	float h, L, A;
	printf ("Digite a largura em cm:");
	scanf ("%f",&L);
	printf ("Digite a altura em cm:");
	scanf ("%f",&h);
	A=L*h;
	printf ("Area do retangulo: %f cm²", A);	
	
	
	
	
	return 0;
}
