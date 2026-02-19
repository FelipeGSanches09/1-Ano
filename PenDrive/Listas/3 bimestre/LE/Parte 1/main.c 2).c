#include <stdio.h>
#include <stdlib.h>
int main(int argc, char *argv[]) {
	int a[6], cont;
	printf("Digite 6 valores:");
	for(cont=0; cont<=5; cont++) {
		scanf ("%d",&a[cont]);		
	}
	for(cont=0;cont<=5;cont++){
		printf("Seu valor digitado: %d\n", a[cont]);	
	}	
	
	return 0;
}
