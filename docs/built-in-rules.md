# Built-in rule catalog

[Українська](uk/built-in-rules.md)

The catalog counts **120 core** and **4 optional document** rule codes once each across all API modes. The diagnostic and report codes are separate.

| Code | Default message |
| --- | --- |
| `AFTER` | The value must follow the boundary. |
| `ALL` | Every item must satisfy the rule. |
| `ALLOWED_CHARACTERS` | Use only the allowed characters. |
| `ALPHABETIC` | Use letters only. |
| `ALPHANUMERIC` | Use letters or digits. |
| `ANY` | An item must satisfy the rule. |
| `ASCII` | Use ASCII characters. |
| `ASSIGNABLE_TO` | The value is incompatible with the required type. |
| `BASE64` | Enter valid standard Base64. |
| `BASE64_URL` | Enter valid unpadded Base64URL. |
| `BEFORE` | The value must precede the boundary. |
| `BIC` | Enter a valid BIC format. |
| `CBOR` | Enter a valid bounded CBOR item. |
| `CIDR` | Enter a valid IP prefix. |
| `CONTAINS` | The text must contain the specified fragment. |
| `COUNTRY_CODE` | Enter a valid ISO 3166-1 alpha-2 country code. |
| `CREDIT_CARD_NUMBER` | Enter a card number with a valid checksum. |
| `CURRENCY_CODE` | Enter a supported ISO 4217 currency code. |
| `DATE_BETWEEN` | The value is outside the allowed time range. |
| `DIRECTORY_EXISTS` | An existing directory is required. |
| `DOES_NOT_CONTAIN` | The text must omit the specified fragment. |
| `DOMAIN` | Enter a valid DNS domain. |
| `EAN_13` | Enter a valid EAN-13. |
| `EAN_8` | Enter a valid EAN-8. |
| `EMAIL` | Enter a valid email address. |
| `EMPTY` | Enter an empty string. |
| `ENDS_WITH` | The text must end with the specified fragment. |
| `ENUM_ALLOWED` | Select an allowed enum constant. |
| `ENUM_DEFINED` | Select a declared enum constant. |
| `EVEN` | Enter an even integer. |
| `EXACT_TYPE` | The runtime type is incorrect. |
| `FILE_CONTENT` | The file does not have the expected format. |
| `FILE_EXISTS` | An existing file is required. |
| `FILE_EXTENSION` | The file extension is not allowed. |
| `FILE_NAME` | Enter a valid portable file name. |
| `FILE_NOT_EMPTY` | A nonempty file is required. |
| `FILE_SIZE` | The file size is outside the configured bounds. |
| `FINITE` | Enter a finite number. |
| `FLAGS` | Select a valid combination of flags. |
| `FORBIDDEN_CHARACTERS` | Remove the forbidden characters. |
| `FUTURE` | Enter a value in the future. |
| `GREATER_OR_EQUAL` | The number is below its lower bound. |
| `GREATER_THAN` | The number must exceed the lower bound. |
| `GTIN` | Enter a valid GTIN. |
| `GUID` | Enter a valid GUID. |
| `HEX` | Use hexadecimal characters. |
| `HEX_COLOR` | Enter a valid CSS hex color. |
| `HSL` | Enter an HSL color with percentage saturation and lightness. |
| `IBAN` | Enter a valid IBAN format and checksum. |
| `IMAGE_FILE` | A recognizable image is required. |
| `IN_RANGE` | The number is outside the allowed range. |
| `IPV4` | Enter a valid IPv4 address. |
| `IPV6` | Enter a valid IPv6 address. |
| `IP_ADDRESS` | Enter a valid IP address. |
| `ISBN_10` | Enter a valid ISBN-10. |
| `ISBN_13` | Enter a valid ISBN-13. |
| `ISSN` | Enter a valid ISSN. |
| `JSON` | Enter a valid JSON document within the limits. |
| `LANGUAGE_CODE` | Enter a supported language tag. |
| `LENGTH` | The text has an invalid length. |
| `LENGTH_BETWEEN` | The text length is outside the allowed range. |
| `LESS_OR_EQUAL` | The number exceeds its upper bound. |
| `LESS_THAN` | The number must be below its upper bound. |
| `LINE_COUNT` | The line count is outside the allowed range. |
| `LOWER_CASE` | Use lowercase text. |
| `LUHN` | Enter a valid Luhn checksum. |
| `MAC_ADDRESS` | Enter a valid MAC address. |
| `MATCHES` | The text does not match the required pattern. |
| `MAX_COUNT` | The collection has too many items. |
| `MAX_LENGTH` | The text is longer than allowed. |
| `MIME_TYPE` | Enter a valid media type. |
| `MINIMUM_AGE` | The minimum age is not met. |
| `MIN_COUNT` | The collection has too few items. |
| `MIN_LENGTH` | The text is shorter than allowed. |
| `MULTIPLE_OF` | The number must be divisible by the specified divisor. |
| `NEGATIVE` | Enter a negative number. |
| `NONE` | No item may satisfy the rule. |
| `NON_NEGATIVE` | Enter zero or a positive number. |
| `NON_POSITIVE` | Enter zero or a negative number. |
| `NON_ZERO` | Enter a nonzero number. |
| `NORMALIZED` | The text is not in the required normalization form. |
| `NOT_DEFAULT` | Enter a non-default value. |
| `NOT_EMPTY` | Enter a non-empty value. |
| `NOT_NAN` | Enter a value other than NaN. |
| `NOT_NULL` | A value is required. |
| `NOT_WHITE_SPACE` | Enter text with a visible character. |
| `NO_CONTROL` | Remove control characters. |
| `NO_WHITE_SPACE` | Remove whitespace. |
| `NULL` | The value must be null. |
| `NUMERIC` | Use decimal digits only. |
| `ODD` | Enter an odd integer. |
| `OUT_OF_RANGE` | The number must be outside the specified range. |
| `PASSWORD` | Choose a password that satisfies the policy. |
| `PAST` | Enter a value in the past. |
| `PATH` | Enter a valid path. |
| `PATH_BOUNDARY` | The path is outside the allowed directory or traverses a link. |
| `PDF_FILE` | A recognizable PDF is required. |
| `PHONE` | Enter an international E.164 phone number. |
| `PORT` | Enter a port between 1 and 65535. |
| `POSITIVE` | Enter a positive number. |
| `POSTAL_CODE` | Enter a postal code in the configured format. |
| `REPEATED_CHARACTERS` | Avoid long runs of the same character. |
| `RGB` | Enter an RGB color with channels between 0 and 255. |
| `RGBA` | Enter an RGBA color with alpha between 0 and 1. |
| `SEMVER` | Use a Semantic Versioning 2.0 version. |
| `STARTS_WITH` | The text must start with the specified fragment. |
| `STRONG_PASSWORD` | Choose a longer and less predictable password. |
| `TODAY` | Enter today’s date. |
| `TOML` | Enter a valid bounded TOML document. |
| `ULID` | Enter a valid ULID. |
| `UNICODE` | The text contains invalid Unicode. |
| `UNIQUE` | The collection must have unique values or keys. |
| `UPC_A` | Enter a valid UPC-A. |
| `UPPER_CASE` | Use uppercase text. |
| `URI` | Enter a valid URI. |
| `URL` | Enter an absolute HTTP or HTTPS URL. |
| `UTF8` | Valid UTF-8 is required. |
| `WEEKDAY` | Select a weekday. |
| `WEEKEND` | Select a weekend date. |
| `WORD_COUNT` | The word count is outside the allowed range. |
| `XML` | Enter a valid XML document without a DTD. |
| `XML_SCHEMA` | The XML document does not match its schema. |
| `YAML` | Enter a valid bounded YAML document. |
| `ZIP_FILE` | A recognizable bounded ZIP archive is required. |
