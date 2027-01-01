import { ConditionDto } from "../conditions/ConditionDto";
import { ReferenceDto } from "../objects/reference/ReferenceDto";
import { DictionaryDto } from "../objects/dictionary/DictionaryDto";
import { MetaSetDto } from "../meta/MetaSetDto";
import { SchemaRuleDto } from "./SchemaRuleDto";
import { DataMode } from "../meta/enums/DataMode";
import { DataValueTypes } from "../enums/DataValueTypes";
import { AccessibilityLevels } from "../meta/enums/AccessibilityLevels";
import { InheritanceLevels } from "../enums/InheritanceLevels";
import { ClassReferenceDto } from "../assemblies/ClassReferenceDto";
import { MetaDataDto } from "../meta/MetaDataDto";

export interface SchemaDto {
    id: string;
    name: string;
    index?: number;
    rules: SchemaRuleDto[];
    children: SchemaDto[];
    items: SchemaDto[];
    condition: ConditionDto;
    "ref": ReferenceDto;
    title: DictionaryDto;
    description: DictionaryDto;
    detail: MetaSetDto;
    valueType: DataValueTypes;
    definition: string;
    "class": ClassReferenceDto;
    groupId: string;
    "default.items": MetaDataDto[];
    aliases: string[];
    "data.modes": DataMode[];
    "items.minNumber"?: number;
    "items.maxNumber"?: number;
    isAllocatable?: boolean;
    isStatic?: boolean;
    label: string;
    "accessibility.level": AccessibilityLevels;
    "inheritance.level": InheritanceLevels;
}
