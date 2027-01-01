

import { ClassReferenceDto } from "../assemblies/ClassReferenceDto";
import { DataValueTypes } from "../enums/DataValueTypes";
import { ReferenceDto } from "../objects/reference/ReferenceDto";
import { SchemaDto } from "../schema/SchemaDto";

export interface MetaDataDto {
    id: string;
    name: string;
    index?: number;
    ref: ReferenceDto;
    schema: SchemaDto;
    valueType: DataValueTypes;
    definition: string;
    class: ClassReferenceDto;
}
