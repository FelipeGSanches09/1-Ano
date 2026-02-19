#include <stdio.h>
#include <stdlib.h>

int main(int argc, char *argv[]) {
	int a[4][4], maior, cont1, cont2;
	for (cont2=0; cont2<=3; cont2++){
		for (cont1=0; cont1<=3; cont1++){
			printf ("Digite um numero\n");
			scanf ("%d", &a[cont1][cont2]);
		}
	}

	maior = 0;
	printf ("Maiores que 10\n");
	for (cont2=0; cont2<=3; cont2++){
		for (cont1=0; cont1<=3; cont1++){
			if (a[cont1][cont2] > 10){
				maior = maior +1;
				printf ("%d\n", a[cont1][cont2]);
			}	
		}

	}
	printf ("Quantidade: %d", maior);
	return 0;
}
