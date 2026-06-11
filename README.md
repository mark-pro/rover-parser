# Rover Parser

## System Requirements

- [dotnet 10 or greater](https://dotnet.microsoft.com/en-us/download)

## Running the application

Ensure that you have dotnet 10 installed. Check by running `dotnet --version` in your terminal.

1. Clone the repository using your favorite `git` tool
2. cd `path/to/rover-parser`
3. `dotnet run -- "{optional: string to parse}"`

## Approach

The approach taken was to create 2 distinct modules. The first of which is the parser which aims to produce alternative value outputs during the parsing of input. My reasoning is to convey intent when it comes to what the function may produce. That is, I want to ensure that it is clear to consuming functions that the output can either be a success or a failure and have consumers account for the proper permutations of the functions. My goal is to have the parser parse in a single pass, preventing multiple iterations over the input string when parsing. Second, I wanted to make a formatter with and interface and a base or default implementation and then expose simpler, predefined, singleton formatters which can be chosen allowing consumers to choose between output formatters if desired.

I wanted to apply a few techniques for a rather simple project. The first is a procedural approach for the parser as we do not need a class instance to keep track of parsing states nor, based on current requirements, will we need multiple grammar parsers which led to the decision of making a `static class` for the parser. If the rules change or if multiple parser versions are required we would need to define a common interface with multiple implementations. I also wanted to demonstrate the use of interfaces and inversion by defining a common formatter interface with a default implementation. It was not apparent to me that a proper abstraction was needed as we can apply polymorphism by providing a custom function to the `DefaultFormatter`.

Finally, I wanted to explore the use of records as algebraic data types, switch expressions, errors as values to cut down on stack tracing and `try...catch` blocks, and have explore newer syntax in C# 14 such as spreading collection types. C# 14 is the latest version at the time of publication.

## Considerations

1. Unit tests are missing
2. Edge case grammar needs more clarification, interpretation is literal
3. The parser is treating whitespace as negligible
4. Attempt to make the parser efficient by achieving o(n)

## Requirements

Using the technology of your choice, convert the following string: 

`"(id, name, email, type(id, name, customFields(c1, c2, c3)), externalId)"`

To this output: 
```
- id
- name
- email
- type
  - id
  - name
  - customFields
    - c1
    - c2
    - c3
- externalId
``` 

And also to this output:
```
- email
- externalId
- id
- name
- type
  - customFields
    - c1
    - c2
    - c3
  - id
  - name
```

Please send access to the source and a runnable copy of your app.
