# Brimborium.Akloisbissle.Naeschig

Render data to code.

## AKBNParameter

Properties:

- Value (a AKBNValue)
- ListRequirement (a List&lt;AKBNRequirement&gt; )

The Value should met all requirements.

## AKBNValue and AKBNValue&lt;T&gt;

Properties:

- Value (a T)
- ListAmbience (a List&lt;AKBNValue&gt; )

The ListAmbience is a list of AKBNValue that are related to this AKBNValue.
The ListAmbience can be used to check if the Value meets the requirements of the AKBNParameter.

## AKBNRequirement

Can check if a AKBNValue meets the requirement.


## AKBNTemplate

A AKBNTemplate renders code.
The subclasses of AKBNTemplate contain AKBNParameter-s, that are needed for generating the code.
Also AKBNScope