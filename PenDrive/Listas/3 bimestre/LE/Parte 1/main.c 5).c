#include <stdio.h>
#include <stdlib.h>

int main(int argc, char *argv[]) {
	 
	int cont, ver, par, a[10];
	
	for (cont=0; cont <= 9; cont++){
		printf ("Digite um valor\n");
		scanf ("%d",&a[cont]);	
	}
	
	printf ("Numeros Pares\n ");
	for (cont=0; cont <= 9; cont++){
		par = a[cont] % 2;
		if (par == 0){
			ver = ver+1;
			printf ("%d\n", a[cont]);
		}
	}
	printf ("Quantidade: %d", ver);

	return 0;
}

