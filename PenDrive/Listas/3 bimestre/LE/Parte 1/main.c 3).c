#include <stdio.h>
#include <stdlib.h>

int main(int argc, char *argv[]) {
	float a[10];
	int cont;
	
	for (cont=0; cont <= 9; cont++){
		printf ("Digite um valor\n");
		scanf ("%f",&a[cont]);	
	}
	
	for (cont=0; cont <= 9; cont++){
		printf ("Conjunto A: %f\n", a[cont]);
	}

	return 0;
}
