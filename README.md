# Readin JSON File

In this project I want to making a class to represent a Json file that contains load patterns and load combination according to Iranian buiding code.

## Summery

- First find out the Json Structure

- Then create a class according to Json sructure

## Table of loads

|Load Patterns||||||
|-|-|-|-|-|-|
|Dead|Live|Snow|Mass|Seismic|Drift|
|DL|LL|Snow|Mass|EX|EX-Drift|
|SD|LRoof|-|-|EY|EY-Drift|
|-|LLPartition|-|-|EXall|-|
|-|LLR0.5|-|-|EYall|-|
|-|LLR||-|-|-|

### Json Structure
 ```txt
DefaultConfig (root object)
├── LoadPatterns (dictionary of categories)
│   ├── "Dead" (category) → Dictionary of load patterns
│   │   ├── "DL" → LoadPattern object {Type, SelfWeight, LateralLoad}
│   │   └── "SD" → LoadPattern object
│   ├── "Quake" (category) → Dictionary of load patterns
│   │   ├── "EX" → LoadPattern object {Type, SelfWeight, LateralLoad, ECC, C, K, Direction}
│   │   └── ...
└── LoadCombinations (dictionary)
    ├── "1" → LoadCombination object {Name, Type, Factors}
    ├── "2" → LoadCombination object
    └── ...
```

