#include <stdio.h>
#include <stdlib.h>
int main(int argc, char *argv[]) {
	int a[10],maior ,pos,cont;
	printf("Digite 10 valores para A: \n");
	for (cont=0; cont <= 9; cont++){
		scanf ("%d",&a[cont]);	
		if(maior<a[cont]){
			maior=a[cont];
			pos = cont;
		}		
	}
	printf("O maior valor que voce  digitou: %d, posicao %d\n",maior, pos);
	
	return 0;
}

