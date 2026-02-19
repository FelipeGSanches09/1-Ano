#include <stdio.h>
#include <stdlib.h>



int main(int argc, char *argv[]) {
	float B, h, A;
	printf ("Digite o valor da altura:");
	scanf ("%f",&h);
	printf ("Digite o valor da base:");
	scanf ("%f",&B);
	A=B*h;
	printf ("O valor da area sera %f", A);
	
	return 0;
}
